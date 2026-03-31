using Shared.Common;
using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.CreateContract;

public class CreateContractCommand : IRequest<ApiResponse<ContractResponse>>
{
    public CreateContractRequest Dto { get; set; }
    public Guid CreatedBy { get; set; }

    public CreateContractCommand(CreateContractRequest dto, Guid createdBy)
    {
        Dto = dto;
        CreatedBy = createdBy;
    }
}

public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, ApiResponse<ContractResponse>>
{
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IPackageSelectionRepository _packageSelectRepo;
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IPdfGeneratorService _pdfGeneratorService;
    private readonly ICloudinaryService _imageStorageService;
    private readonly IEmailService _emailService;

    public CreateContractCommandHandler(
        IFranchiseeRepository franchiseeRepo,
        IFranchiseContractRepository contractRepo,
        IPackageSelectionRepository packageSelectRepo,
        IFranchiseApplicationRepository applicationRepo,
        IPdfGeneratorService pdfGeneratorService,
        ICloudinaryService imageStorageService,
        IEmailService emailService)
    {
        _franchiseeRepo = franchiseeRepo;
        _contractRepo = contractRepo;
        _packageSelectRepo = packageSelectRepo;
        _applicationRepo = applicationRepo;
        _pdfGeneratorService = pdfGeneratorService;
        _imageStorageService = imageStorageService;
        _emailService = emailService;
    }

    public async Task<ApiResponse<ContractResponse>> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var franchisee = await _franchiseeRepo.GetFranchiseeByIdAsync(dto.FranchiseeId);
        if (franchisee == null)
            throw new ApiException(ResponseError.FranchiseeNotFound);

        if (franchisee.Status != FranchiseeStatus.Active)
            throw new ApiException(ResponseError.FranchiseeNotActive);

        var hasActiveContract = await _contractRepo.HasActiveContractAsync(dto.FranchiseeId);
        if (hasActiveContract)
            throw new ApiException(ResponseError.FranchiseeActiveContractExists);

        var year = DateTime.UtcNow.Year;
        var seq = await _contractRepo.GetNextSequenceAsync(year);
        var code = $"FC-{year}-{seq:D3}";

        var packageSelection = await _packageSelectRepo.GetPackageByApplicationId(dto.ApplicationId);
        if (packageSelection == null)
            throw new ApiException(ResponseError.PackageSelectionNotFound);

        var application = await _applicationRepo.GetApplicationByIdAsync(dto.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        var contract = new FranchiseContract
        {
            Id = Guid.NewGuid(),
            Code = code,
            FranchiseeId = dto.FranchiseeId,
            RoyaltyRate = packageSelection.ProposedRoyaltyRate,
            StartDate = dto.StartDate,
            EndDate = dto.StartDate.AddMonths(packageSelection.ProposedDurationMonths),
            Region = application.PreferredRegion,
            Status = ContractStatus.Sent,
            CreatedBy = request.CreatedBy,
            DurationMonths = packageSelection.ProposedDurationMonths,
            PackageSelectionId = packageSelection.Id,
            SigningTokenId = Guid.NewGuid(),
            SigningTokenExpiresAt = ContractSigningMetadata.CreateExpiryUtc(),
            CreatedAt = DateTime.UtcNow
        };
        contract.OriginalPdfFingerprint = ContractSigningMetadata.BuildFingerprint(
            contract.Id,
            contract.SigningTokenId,
            contract.Code);

        await _contractRepo.CreateContractAsync(contract);

        try
        {
            var pdfBytes = await _pdfGeneratorService.GenerateContractPdfAsync(contract.Id);
            using var pdfStream = new MemoryStream(pdfBytes);
            var fileName = $"contract_{contract.Code}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            var pdfUrl = await _imageStorageService.UploadImageAsync(pdfStream, fileName, "application/pdf");
            contract.ContractFileUrl = pdfUrl;
            contract.OriginalPdfHash = ContractSigningMetadata.ComputeSha256(pdfBytes);
            await _contractRepo.UpdateContractAsync(contract);
        }
        catch (Exception ex) { Console.WriteLine($"PDF error: {ex.Message}"); }

        try
        {
            await _emailService.PublishContractNotificationAsync(
                franchisee.Email, franchisee.FullName, contract.Code,
                contract.RoyaltyRate, contract.StartDate, contract.EndDate,
                contract.Region, contract.Id, contract.SigningTokenId,
                contract.SigningTokenExpiresAt ?? ContractSigningMetadata.CreateExpiryUtc());
        }
        catch (Exception ex) { Console.WriteLine($"Email event publish error: {ex.Message}"); }

        return ApiResponse<ContractResponse>.Success(new ContractResponse
        {
            Id = contract.Id,
            Code = contract.Code,
            FranchiseeId = contract.FranchiseeId,
            FranchiseeName = franchisee.FullName,
            RoyaltyRate = contract.RoyaltyRate,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Region = contract.Region,
            Status = contract.Status.ToString(),
            CreatedAt = contract.CreatedAt
        }, "Contract created successfully");
    }
}
