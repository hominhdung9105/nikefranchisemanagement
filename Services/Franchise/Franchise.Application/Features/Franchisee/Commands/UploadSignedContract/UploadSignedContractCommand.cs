using Franchise.Application.Common;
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
    public string AccessToken { get; set; }
    public string? VerificationToken { get; set; }

    public UploadSignedContractCommand(
        IFormFile file,
        Guid contractId,
        Guid franchiseeId,
        string accessToken,
        string? verificationToken = null,
        bool skipOwnershipValidation = false)
    {
        File = file;
        ContractId = contractId;
        FranchiseeId = franchiseeId;
        AccessToken = accessToken;
        VerificationToken = verificationToken;
        SkipOwnershipValidation = skipOwnershipValidation;
    }
}

public class UploadSignedContractCommandHandler : IRequestHandler<UploadSignedContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly ILogger<UploadSignedContractCommandHandler> _logger;
    private readonly IFranchiseIntegrationService _integrationService;
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IContractAccessTokenService _contractAccessTokenService;

    public UploadSignedContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        ICloudinaryService cloudinaryService,
        ILogger<UploadSignedContractCommandHandler> logger,
        IFranchiseIntegrationService integrationService,
        IFranchiseApplicationRepository applicationRepo,
        IContractAccessTokenService contractAccessTokenService)
    {
        _contractRepo = contractRepo;
        _cloudinaryService = cloudinaryService;
        _logger = logger;
        _integrationService = integrationService;
        _applicationRepo = applicationRepo;
        _contractAccessTokenService = contractAccessTokenService;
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

        if (contract.Status == ContractStatus.FranchiseeSigned || contract.SigningTokenUsedAt.HasValue)
            throw new ApiException(ResponseError.ContractAlreadySigned);

        if (contract.Status != ContractStatus.Sent)
            throw new ApiException(ResponseError.ContractInvalidStatusForUpload);

        if (!contract.SigningTokenExpiresAt.HasValue || contract.SigningTokenExpiresAt <= DateTime.UtcNow)
            throw new ApiException(ResponseError.TokenExpired);

        if (!_contractAccessTokenService.TryValidateContractAccessToken(
                request.AccessToken,
                contract.Id,
                contract.SigningTokenId,
                contract.SigningTokenExpiresAt.Value))
        {
            throw new ApiException(ResponseError.Unauthorized);
        }

        if (request.SkipOwnershipValidation)
        {
            if (!contract.SigningOtpVerificationId.HasValue ||
                !contract.SigningOtpVerificationExpiresAt.HasValue ||
                contract.SigningOtpVerificationExpiresAt <= DateTime.UtcNow)
            {
                throw new ApiException(ResponseError.ContractSigningVerificationRequired);
            }

            if (!_contractAccessTokenService.TryValidateSigningVerificationToken(
                    request.VerificationToken ?? string.Empty,
                    contract.Id,
                    contract.SigningTokenId,
                    contract.SigningOtpVerificationId.Value,
                    contract.SigningOtpVerificationExpiresAt.Value))
            {
                throw new ApiException(ResponseError.ContractSigningVerificationRequired);
            }
        }

        var expectedHiddenProof = ContractSigningMetadata.BuildHiddenPdfProof(
            contract.Id,
            contract.SigningTokenId,
            contract.OriginalPdfFingerprint ?? string.Empty,
            contract.Code);

        string pdfUrl;
        try
        {
            await using var stream = request.File.OpenReadStream();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            var fileBytes = memoryStream.ToArray();

            var verificationResult = ContractSigningMetadata.VerifyUploadedPdf(
                fileBytes,
                expectedHiddenProof);

            if (verificationResult != UploadedPdfVerificationResult.HiddenProofMatched)
                throw new ApiException(ResponseError.SignedPdfVerificationFailed);

            _logger.LogInformation(
                "Signed PDF for contract {ContractId} matched {VerificationResult}.",
                request.ContractId,
                verificationResult);

            var fileName = $"signed_{contract.Code}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            using var uploadStream = new MemoryStream(fileBytes);
            pdfUrl = await _cloudinaryService.UploadImageAsync(uploadStream, fileName, "application/pdf");
        }
        catch (ApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload failed for contract {ContractId}", request.ContractId);
            throw new ApiException(ResponseError.UploadFailed);
        }

        contract.SignedContractFileUrl = pdfUrl;
        contract.FranchiseeSignedAt = DateTime.UtcNow;
        contract.FranchiseeSignatureData = pdfUrl;
        contract.SigningTokenUsedAt = DateTime.UtcNow;
        contract.SigningOtpHash = null;
        contract.SigningOtpExpiresAt = null;
        contract.SigningOtpRequestedAt = null;
        contract.SigningOtpVerifiedAt = null;
        contract.SigningOtpVerificationId = null;
        contract.SigningOtpVerificationExpiresAt = null;
        contract.Status = ContractStatus.FullySigned;
        await _contractRepo.UpdateContractAsync(contract);

        if (contract.Franchisee != null)
            await _applicationRepo.UpdateApplicationStatusAsync(contract.Franchisee.ApplicationId, ApplicationStatus.Contracted);

        await _integrationService.ProvisionFranchiseeAccountAsync(contract.FranchiseeId, contract.Id);

        return ApiResponse<string>.Success("Signed PDF uploaded successfully");
    }
}
