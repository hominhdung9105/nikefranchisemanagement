namespace Franchise.Application.Interface.Services
{
    public interface IEmailService
    {
        Task PublishApplicationSubmittedAsync(string toEmail, string franchiseeName, string applicationCode, string applicationStatus);
        Task PublishApplicationApprovedAsync(string toEmail, string franchiseeName, string applicationCode);
        Task PublishApplicationRejectedAsync(string toEmail, string franchiseeName, string applicationCode, string rejectReason);
        Task PublishConsultantAssignedAsync(string toEmail, string franchiseeName, string applicationCode);
        Task PublishSiteInspectionApprovedAsync(string toEmail, string franchiseeName, string applicationCode);
        Task PublishSiteInspectionRejectedAsync(string toEmail, string franchiseeName, string applicationCode, string reviewNote);
        Task PublishContractNotificationAsync(string toEmail, string franchiseeName, string contractCode, decimal royaltyRate, DateTime startDate, DateTime endDate, string region, Guid contractId, Guid signingTokenId, DateTime signingTokenExpiresAtUtc);
        Task PublishContractSentAsync(string toEmail, string franchiseeName, string contractCode);
        Task PublishContractSigningOtpAsync(string toEmail, string franchiseeName, string contractCode, string otpCode, int expiresInMinutes);
    }
}
