using Shared.Common;
using Franchise.Application.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.SendContract;

public class SendContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }
    public SendContractCommand(Guid contractId) => ContractId = contractId;
}

public class SendContractCommandHandler : IRequestHandler<SendContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IEmailService _emailService;
    private readonly IPdfGeneratorService _pdfGeneratorService;
    private readonly ICloudinaryService _cloudinaryService;

    public SendContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        IEmailService emailService,
        IPdfGeneratorService pdfGeneratorService,
        ICloudinaryService cloudinaryService)
    {
        _contractRepo = contractRepo;
        _emailService = emailService;
        _pdfGeneratorService = pdfGeneratorService;
        _cloudinaryService = cloudinaryService;
    }

    public async Task<ApiResponse<string>> Handle(SendContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        if (contract.Status is not ContractStatus.Sent and not ContractStatus.Expired)
            throw new ApiException(ResponseError.ContractInvalidStatusForUpload);

        contract.Status = ContractStatus.Sent;
        contract.SigningTokenId = Guid.NewGuid();
        contract.SigningTokenExpiresAt = ContractSigningMetadata.CreateExpiryUtc();
        contract.SigningTokenUsedAt = null;
        contract.OriginalPdfFingerprint = ContractSigningMetadata.BuildFingerprint(
            contract.Id,
            contract.SigningTokenId,
            contract.Code);

        var pdfBytes = await _pdfGeneratorService.GenerateContractPdfAsync(contract.Id);
        using var pdfStream = new MemoryStream(pdfBytes);
        var fileName = $"contract_{contract.Code}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        contract.ContractFileUrl = await _cloudinaryService.UploadImageAsync(pdfStream, fileName, "application/pdf");
        contract.OriginalPdfHash = ContractSigningMetadata.ComputeSha256(pdfBytes);
        await _contractRepo.UpdateContractAsync(contract);

        var franchisee = contract.Franchisee;
        if (franchisee != null)
        {
            await _emailService.PublishContractNotificationAsync(
                franchisee.Email,
                franchisee.FullName,
                contract.Code,
                contract.RoyaltyRate,
                contract.StartDate,
                contract.EndDate,
                contract.Region,
                contract.Id,
                contract.SigningTokenId,
                contract.SigningTokenExpiresAt ?? ContractSigningMetadata.CreateExpiryUtc());
        }

        return ApiResponse<string>.Success("Contract sent successfully");
    }
}
