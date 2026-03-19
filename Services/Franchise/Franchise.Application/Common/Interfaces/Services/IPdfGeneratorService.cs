namespace Franchise.Application.Interface.Services
{
    public interface IPdfGeneratorService
    {
        /// <summary>
        /// Generate PDF contract document with franchisee and contract details
        /// </summary>
        /// <param name="contractId">Contract ID to generate PDF for</param>
        /// <returns>PDF file as byte array</returns>
        Task<byte[]> GenerateContractPdfAsync(Guid contractId);
    }
}
