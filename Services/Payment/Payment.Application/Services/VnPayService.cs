using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Payment.Application.Interfaces.Services;
using Payment.Application.Options;

namespace Payment.Application.Services
{
    public class VnPayService : IVnPayService
    {
        private readonly VnPayOptions _options;

        public VnPayService(IOptions<VnPayOptions> options)
        {
            _options = options.Value;
        }

        public string CreatePaymentUrl(
            string transactionRef,
            decimal amount,
            string orderInfo,
            string returnUrl,
            string clientIp,
            DateTime createdAtUtc)
        {
            if (string.IsNullOrWhiteSpace(_options.BaseUrl))
                throw new InvalidOperationException("VNPay BaseUrl is not configured");
            if (string.IsNullOrWhiteSpace(_options.TmnCode))
                throw new InvalidOperationException("VNPay TmnCode is not configured");
            if (string.IsNullOrWhiteSpace(_options.HashSecret))
                throw new InvalidOperationException("VNPay HashSecret is not configured");

            var vnpAmount = (long)Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);
            var createDate = createdAtUtc.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

            var values = new SortedDictionary<string, string>(StringComparer.Ordinal)
            {
                ["vnp_Version"] = "2.1.0",
                ["vnp_Command"] = "pay",
                ["vnp_TmnCode"] = _options.TmnCode,
                ["vnp_Amount"] = vnpAmount.ToString(CultureInfo.InvariantCulture),
                ["vnp_CreateDate"] = createDate,
                ["vnp_CurrCode"] = "VND",
                ["vnp_IpAddr"] = clientIp,
                ["vnp_Locale"] = "vn",
                ["vnp_OrderInfo"] = orderInfo,
                ["vnp_OrderType"] = "other",
                ["vnp_ReturnUrl"] = returnUrl,
                ["vnp_TxnRef"] = transactionRef
            };

            var queryString = BuildQueryString(values);
            var secureHash = ComputeHmacSha512(_options.HashSecret, queryString);

            return $"{_options.BaseUrl}?{queryString}&vnp_SecureHash={secureHash}";
        }

        public bool ValidateSignature(IReadOnlyDictionary<string, string?> queryParams)
        {
            if (!queryParams.TryGetValue("vnp_SecureHash", out var providedHash) || string.IsNullOrWhiteSpace(providedHash))
                return false;

            var data = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var (key, value) in queryParams)
            {
                if (string.IsNullOrWhiteSpace(key))
                    continue;
                if (!key.StartsWith("vnp_", StringComparison.Ordinal))
                    continue;
                if (string.Equals(key, "vnp_SecureHash", StringComparison.Ordinal) ||
                    string.Equals(key, "vnp_SecureHashType", StringComparison.Ordinal))
                    continue;
                if (value is null)
                    continue;

                data[key] = value;
            }

            var raw = BuildQueryString(data);
            var expected = ComputeHmacSha512(_options.HashSecret, raw);
            return string.Equals(providedHash, expected, StringComparison.OrdinalIgnoreCase);
        }

        public string? GetTransactionRef(IReadOnlyDictionary<string, string?> queryParams)
            => queryParams.TryGetValue("vnp_TxnRef", out var v) ? v : null;

        public string? GetResponseCode(IReadOnlyDictionary<string, string?> queryParams)
            => queryParams.TryGetValue("vnp_ResponseCode", out var v) ? v : null;

        public string? GetTransactionNo(IReadOnlyDictionary<string, string?> queryParams)
            => queryParams.TryGetValue("vnp_TransactionNo", out var v) ? v : null;

        public bool IsSuccess(IReadOnlyDictionary<string, string?> queryParams)
        {
            var responseCode = GetResponseCode(queryParams);
            queryParams.TryGetValue("vnp_TransactionStatus", out var transactionStatus);

            if (string.Equals(responseCode, "00", StringComparison.Ordinal))
            {
                if (string.IsNullOrWhiteSpace(transactionStatus))
                    return true;
                return string.Equals(transactionStatus, "00", StringComparison.Ordinal);
            }

            return false;
        }

        private static string BuildQueryString(SortedDictionary<string, string> values)
        {
            var sb = new StringBuilder();
            foreach (var (k, v) in values)
            {
                if (sb.Length > 0)
                    sb.Append('&');
                sb.Append(WebUtility.UrlEncode(k));
                sb.Append('=');
                sb.Append(WebUtility.UrlEncode(v));
            }
            return sb.ToString();
        }

        private static string ComputeHmacSha512(string key, string data)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var dataBytes = Encoding.UTF8.GetBytes(data);

            using var hmac = new HMACSHA512(keyBytes);
            var hash = hmac.ComputeHash(dataBytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
