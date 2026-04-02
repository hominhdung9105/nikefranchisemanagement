using System.Security.Cryptography;
using System.Text;

namespace Franchise.Application.Common;

public static class ContractSigningMetadata
{
    public const int DefaultTokenLifetimeHours = 24;
    public const string HiddenPdfProofPrefix = "NIKE-CONTRACT-PROOF|CID:";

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
}

public enum UploadedPdfVerificationResult
{
    HiddenProofMatched,
    MismatchedContractProof,
    NoContractProofFound
}
