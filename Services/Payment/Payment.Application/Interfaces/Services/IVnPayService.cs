namespace Payment.Application.Interfaces.Services
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(
            string transactionRef,
            decimal amount,
            string orderInfo,
            string returnUrl,
            string clientIp,
            DateTime createdAtUtc);

        bool ValidateSignature(IReadOnlyDictionary<string, string?> queryParams);
        string? GetTransactionRef(IReadOnlyDictionary<string, string?> queryParams);
        bool IsSuccess(IReadOnlyDictionary<string, string?> queryParams);
        string? GetResponseCode(IReadOnlyDictionary<string, string?> queryParams);
        string? GetTransactionNo(IReadOnlyDictionary<string, string?> queryParams);
    }
}
