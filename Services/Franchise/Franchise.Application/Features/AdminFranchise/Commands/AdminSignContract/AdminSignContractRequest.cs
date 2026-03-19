namespace Franchise.Application.Features.AdminFranchise.Commands.AdminSignContract;
{
    public class AdminSignContractRequest
    {
        /// <summary>Base64-encoded or token representing the admin's digital signature.</summary>
        public string SignatureData { get; set; } = string.Empty;
    }
}
