using System.Security.Cryptography;
using System.Text;

namespace Franchise.Application.Common;

public static class ContractSigningMetadata
{
    public const int DefaultTokenLifetimeHours = 24;
    public const string HiddenPdfProofPrefix = "NIKE-CONTRACT-PROOF|CID:";
    private static readonly byte[] PdfHeaderBytes = Encoding.ASCII.GetBytes("%PDF-");

    public static DateTime CreateExpiryUtc()
        => DateTime.UtcNow.AddHours(DefaultTokenLifetimeHours);

    public static string BuildFingerprint(Guid contractId, Guid signingTokenId, string contractCode)
    {
        var raw = $"{contractId:N}:{signingTokenId:N}:{contractCode}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash)[..24];
    }

    public static string BuildHiddenPdfProof(Guid contractId, Guid signingTokenId, string fingerprint, string contractCode)
        => $"NIKE-CONTRACT-PROOF|CID:{contractId:N}|TOKEN:{signingTokenId:N}|FP:{fingerprint}|CODE:{contractCode}";

    public static string ComputeSha256(byte[] bytes)
        => Convert.ToHexString(SHA256.HashData(bytes));

    public static bool ContainsMarker(byte[] bytes, string marker)
    {
        if (bytes.Length == 0 || string.IsNullOrWhiteSpace(marker))
            return false;

        var markerBytes = Encoding.ASCII.GetBytes(marker);
        if (markerBytes.Length > bytes.Length)
            return false;

        for (var i = 0; i <= bytes.Length - markerBytes.Length; i++)
        {
            var matched = true;
            for (var j = 0; j < markerBytes.Length; j++)
            {
                if (bytes[i + j] != markerBytes[j])
                {
                    matched = false;
                    break;
                }
            }

            if (matched)
                return true;
        }

        return false;
    }

    public static byte[] EmbedHiddenPdfProof(byte[] pdfBytes, string hiddenProof)
    {
        if (pdfBytes.Length == 0 || string.IsNullOrWhiteSpace(hiddenProof) || ContainsMarker(pdfBytes, hiddenProof))
            return pdfBytes;

        var withLegacyComment = EmbedLegacyCommentProof(pdfBytes, hiddenProof);
        var withInfoDictionary = EmbedIncrementalInfoProof(withLegacyComment, hiddenProof);
        return withInfoDictionary;
    }

    public static UploadedPdfVerificationResult VerifyUploadedPdf(
        byte[] pdfBytes,
        string expectedHiddenProof)
    {
        if (ContainsMarker(pdfBytes, expectedHiddenProof))
            return UploadedPdfVerificationResult.HiddenProofMatched;

        if (ContainsMarker(pdfBytes, HiddenPdfProofPrefix))
            return UploadedPdfVerificationResult.MismatchedContractProof;

        return UploadedPdfVerificationResult.NoContractProofFound;
    }

    private static int LastIndexOf(byte[] source, byte[] target)
    {
        if (source.Length == 0 || target.Length == 0 || target.Length > source.Length)
            return -1;

        for (var i = source.Length - target.Length; i >= 0; i--)
        {
            var matched = true;
            for (var j = 0; j < target.Length; j++)
            {
                if (source[i + j] != target[j])
                {
                    matched = false;
                    break;
                }
            }

            if (matched)
                return i;
        }

        return -1;
    }

    private static byte[] EmbedLegacyCommentProof(byte[] pdfBytes, string hiddenProof)
    {
        var proofComment = Encoding.ASCII.GetBytes($"\n% {hiddenProof}\n");
        var eofBytes = Encoding.ASCII.GetBytes("%%EOF");
        var eofIndex = LastIndexOf(pdfBytes, eofBytes);

        if (eofIndex < 0)
            return [.. pdfBytes, .. proofComment];

        var result = new byte[pdfBytes.Length + proofComment.Length];
        Buffer.BlockCopy(pdfBytes, 0, result, 0, eofIndex);
        Buffer.BlockCopy(proofComment, 0, result, eofIndex, proofComment.Length);
        Buffer.BlockCopy(pdfBytes, eofIndex, result, eofIndex + proofComment.Length, pdfBytes.Length - eofIndex);
        return result;
    }

    private static byte[] EmbedIncrementalInfoProof(byte[] pdfBytes, string hiddenProof)
    {
        if (!LooksLikePdf(pdfBytes))
            return pdfBytes;

        var pdfText = Encoding.ASCII.GetString(pdfBytes);
        if (!TryGetLastStartXref(pdfText, out var previousStartXref))
            return pdfBytes;

        if (!TryGetLastTrailerValue(pdfText, "/Root", out var rootReference))
            return pdfBytes;

        if (!TryGetLastTrailerIntValue(pdfText, "/Size", out var declaredSize))
            return pdfBytes;

        var nextObjectNumber = Math.Max(declaredSize, GetMaxObjectNumber(pdfText) + 1);
        var escapedProof = EscapePdfLiteralString(hiddenProof);
        var escapedFingerprint = EscapePdfLiteralString(ExtractFingerprint(hiddenProof));

        var metadataObject = new StringBuilder()
            .AppendLine()
            .Append(nextObjectNumber).AppendLine(" 0 obj")
            .AppendLine("<<")
            .AppendLine("/Producer (Nike Franchise Management System)")
            .Append("/Keywords (").Append(escapedProof).AppendLine(")")
            .Append("/Subject (").Append(escapedFingerprint).AppendLine(")")
            .AppendLine(">>")
            .AppendLine("endobj")
            .ToString();

        var metadataOffset = pdfBytes.Length;
        var xrefOffset = metadataOffset + Encoding.ASCII.GetByteCount(metadataObject);
        var xrefSection = new StringBuilder()
            .AppendLine("xref")
            .Append(nextObjectNumber).AppendLine(" 1")
            .Append(metadataOffset.ToString("D10")).AppendLine(" 00000 n ")
            .AppendLine("trailer")
            .AppendLine("<<")
            .Append("/Size ").Append(nextObjectNumber + 1).AppendLine()
            .Append("/Root ").Append(rootReference).AppendLine()
            .Append("/Info ").Append(nextObjectNumber).AppendLine(" 0 R")
            .Append("/Prev ").Append(previousStartXref).AppendLine()
            .AppendLine(">>")
            .AppendLine("startxref")
            .AppendLine(xrefOffset.ToString())
            .AppendLine("%%EOF")
            .ToString();

        return [
            .. pdfBytes,
            .. Encoding.ASCII.GetBytes(metadataObject),
            .. Encoding.ASCII.GetBytes(xrefSection)
        ];
    }

    private static bool LooksLikePdf(byte[] pdfBytes)
        => pdfBytes.Length >= PdfHeaderBytes.Length
           && pdfBytes.AsSpan(0, PdfHeaderBytes.Length).SequenceEqual(PdfHeaderBytes);

    private static bool TryGetLastStartXref(string pdfText, out int startXref)
    {
        startXref = 0;
        var markerIndex = pdfText.LastIndexOf("startxref", StringComparison.Ordinal);
        if (markerIndex < 0)
            return false;

        var numberStart = markerIndex + "startxref".Length;
        while (numberStart < pdfText.Length && char.IsWhiteSpace(pdfText[numberStart]))
            numberStart++;

        var numberEnd = numberStart;
        while (numberEnd < pdfText.Length && char.IsDigit(pdfText[numberEnd]))
            numberEnd++;

        return numberEnd > numberStart
               && int.TryParse(pdfText[numberStart..numberEnd], out startXref);
    }

    private static bool TryGetLastTrailerValue(string pdfText, string key, out string value)
    {
        value = string.Empty;
        var keyIndex = pdfText.LastIndexOf(key, StringComparison.Ordinal);
        if (keyIndex < 0)
            return false;

        var valueStart = keyIndex + key.Length;
        while (valueStart < pdfText.Length && char.IsWhiteSpace(pdfText[valueStart]))
            valueStart++;

        var valueEnd = pdfText.IndexOfAny(['\r', '\n', '>'], valueStart);
        if (valueEnd < 0)
            valueEnd = pdfText.Length;

        value = pdfText[valueStart..valueEnd].Trim();
        return !string.IsNullOrWhiteSpace(value);
    }

    private static bool TryGetLastTrailerIntValue(string pdfText, string key, out int value)
    {
        value = 0;
        return TryGetLastTrailerValue(pdfText, key, out var stringValue)
               && int.TryParse(stringValue, out value);
    }

    private static int GetMaxObjectNumber(string pdfText)
    {
        var maxObjectNumber = 0;
        var searchIndex = 0;

        while (searchIndex < pdfText.Length)
        {
            var objIndex = pdfText.IndexOf(" obj", searchIndex, StringComparison.Ordinal);
            if (objIndex < 0)
                break;

            var numberEnd = objIndex;
            var numberStart = numberEnd - 1;
            while (numberStart >= 0 && char.IsDigit(pdfText[numberStart]))
                numberStart--;

            var generationEnd = numberStart;
            while (numberStart >= 0 && char.IsWhiteSpace(pdfText[numberStart]))
                numberStart--;

            while (numberStart >= 0 && char.IsDigit(pdfText[numberStart]))
                numberStart--;

            var objectNumberText = pdfText[(numberStart + 1)..(generationEnd + 1)].Trim();
            if (int.TryParse(objectNumberText, out var objectNumber))
                maxObjectNumber = Math.Max(maxObjectNumber, objectNumber);

            searchIndex = objIndex + 4;
        }

        return maxObjectNumber;
    }

    private static string ExtractFingerprint(string hiddenProof)
    {
        const string marker = "|FP:";
        var markerIndex = hiddenProof.IndexOf(marker, StringComparison.Ordinal);
        if (markerIndex < 0)
            return hiddenProof;

        var valueStart = markerIndex + marker.Length;
        var valueEnd = hiddenProof.IndexOf('|', valueStart);
        if (valueEnd < 0)
            valueEnd = hiddenProof.Length;

        return hiddenProof[valueStart..valueEnd];
    }

    private static string EscapePdfLiteralString(string value)
        => value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
}

public enum UploadedPdfVerificationResult
{
    HiddenProofMatched,
    MismatchedContractProof,
    NoContractProofFound
}
