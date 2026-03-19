namespace Franchise.Application.Interface.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string body);
        Task SendContractNotificationAsync(string toEmail, string franchiseeName, string contractCode, 
            decimal royaltyRate, DateTime startDate, DateTime endDate, string region, Guid contractId);
    }
}
