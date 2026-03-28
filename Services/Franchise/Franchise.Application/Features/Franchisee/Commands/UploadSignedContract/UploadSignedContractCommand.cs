using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Franchisee.Commands.UploadSignedContract;

public class UploadSignedContractCommand : IRequest<ApiResponse<string>>
{
    public IFormFile File { get; set; }
    public Guid ContractId { get; set; }
    public Guid FranchiseeId { get; set; }
    public bool SkipOwnershipValidation { get; set; }

    public UploadSignedContractCommand(
        IFormFile file,
        Guid contractId,
        Guid franchiseeId,
        bool skipOwnershipValidation = false)
    {
        File = file;
        ContractId = contractId;
        FranchiseeId = franchiseeId;
        SkipOwnershipValidation = skipOwnershipValidation;
    }
}

public class UploadSignedContractCommandHandler : IRequestHandler<UploadSignedContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly ILogger<UploadSignedContractCommandHandler> _logger;
    private readonly IFranchiseIntegrationService _integrationService;

    public UploadSignedContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        ICloudinaryService cloudinaryService,
        ILogger<UploadSignedContractCommandHandler> logger,
        IFranchiseIntegrationService integrationService)
    {
        _contractRepo = contractRepo;
        _cloudinaryService = cloudinaryService;
        _logger = logger;
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<string>> Handle(UploadSignedContractCommand request, CancellationToken cancellationToken)
    {
        if (request.File == null || request.File.Length == 0)
            throw new ApiException(ResponseError.SignedPdfRequired);

        if (!request.File.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) &&
            !request.File.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException(ResponseError.OnlyPdfAllowed);
        }

        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        if (!request.SkipOwnershipValidation && contract.FranchiseeId != request.FranchiseeId)
            throw new ApiException(ResponseError.ContractNotBelongToFranchisee);

        if (contract.Status == ContractStatus.FranchiseeSigned)
            throw new ApiException(ResponseError.ContractAlreadySigned);

        if (contract.Status != ContractStatus.Sent)
            throw new ApiException(ResponseError.ContractInvalidStatusForUpload);

        string pdfUrl;
        try
        {
            using var stream = request.File.OpenReadStream();
            var fileName = $"signed_{contract.Code}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            pdfUrl = await _cloudinaryService.UploadImageAsync(stream, fileName, "application/pdf");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload failed for contract {ContractId}", request.ContractId);
            throw new ApiException(ResponseError.UploadFailed);
        }

        contract.SignedContractFileUrl = pdfUrl;
        await _contractRepo.UpdateContractAsync(contract);

        // Keep current business flow: provision right after signed PDF upload.
        await _integrationService.ProvisionFranchiseeAccountAsync(contract.FranchiseeId, contract.Id);

        return ApiResponse<string>.Success("Signed PDF uploaded successfully");
    }
}
