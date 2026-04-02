using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Payment.Application.Services;

public static class VnPayUrlBuilder
{
    public static string BuildPaymentUrl(
        string baseUrl,
        string tmnCode,
        string hashSecret,
        string txnRef,
        long amountVnd100,
        string orderInfo,
        string returnUrl,
        string ipnUrl,
        string clientIp,
        DateTime createDateUtc)
    {
        var vnTz = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "SE Asia Standard Time" : "Asia/Ho_Chi_Minh");
        var vnNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(createDateUtc, DateTimeKind.Utc), vnTz);
        var create = vnNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        var expire = vnNow.AddMinutes(15).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

        var data = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["vnp_Amount"] = amountVnd100.ToString(CultureInfo.InvariantCulture),
            ["vnp_Command"] = "pay",
            ["vnp_CreateDate"] = create,
            ["vnp_CurrCode"] = "VND",
            ["vnp_ExpireDate"] = expire,
            ["vnp_IpAddr"] = string.IsNullOrWhiteSpace(clientIp) ? "127.0.0.1" : clientIp,
            ["vnp_Locale"] = "vn",
            ["vnp_OrderInfo"] = orderInfo.Length > 255 ? orderInfo[..255] : orderInfo,
            ["vnp_OrderType"] = "other",
            ["vnp_ReturnUrl"] = returnUrl,
            ["vnp_TmnCode"] = tmnCode,
            ["vnp_TxnRef"] = txnRef,
            ["vnp_Version"] = "2.1.0"
        };


        var signData = string.Join("&",
            data.Select(kv => $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));
        var secureHash = HmacSha512Hex(hashSecret, signData);

        var query = string.Join("&", data.Select(kv => $"{kv.Key}={WebUtility.UrlEncode(kv.Value)}"));
        var sep = baseUrl.Contains('?', StringComparison.Ordinal) ? "&" : "?";
        return $"{baseUrl}{sep}{query}&vnp_SecureHash={secureHash}";
    }

    public static bool ValidateSignature(IReadOnlyDictionary<string, string> query, string hashSecret, out string? txnRef, out long amountVnd100, out string? responseCode)
    {
        txnRef = null;
        amountVnd100 = 0;
        responseCode = null;
        if (!query.TryGetValue("vnp_SecureHash", out var receivedHash))
            return false;

        var filtered = query
            .Where(kv => kv.Key.StartsWith("vnp_", StringComparison.Ordinal)
                && kv.Key != "vnp_SecureHash"
                && kv.Key != "vnp_SecureHashType")
            .OrderBy(kv => kv.Key, StringComparer.Ordinal)
            .ToList();

        var signData = string.Join("&",
            filtered.Select(kv => $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));
        var expected = HmacSha512Hex(hashSecret, signData);
        if (!string.Equals(expected, receivedHash, StringComparison.OrdinalIgnoreCase))
            return false;

        txnRef = query.GetValueOrDefault("vnp_TxnRef");
        if (long.TryParse(query.GetValueOrDefault("vnp_Amount"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var a))
            amountVnd100 = a;
        responseCode = query.GetValueOrDefault("vnp_ResponseCode")
            ?? query.GetValueOrDefault("vnp_TransactionStatus");
        return true;
    }

    private static string HmacSha512Hex(string secret, string data)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
