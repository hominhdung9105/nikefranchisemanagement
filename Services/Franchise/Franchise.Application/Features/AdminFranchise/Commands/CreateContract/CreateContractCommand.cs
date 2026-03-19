using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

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

        // Check Franchisee exists and is Active
        var franchisee = await _franchiseeRepo.GetFranchiseeByIdAsync(dto.FranchiseeId);
        if (franchisee == null)
            return ApiResponse<ContractResponse>.Fail("Franchisee not found");

        if (franchisee.Status != FranchiseeStatus.Active)
            return ApiResponse<ContractResponse>.Fail("Franchisee is not Active");

        // Check no existing active contract
        var hasActiveContract = await _contractRepo.HasActiveContractAsync(dto.FranchiseeId);
        if (hasActiveContract)
            return ApiResponse<ContractResponse>.Fail("Franchisee already has an active contract");

        // Generate contract code
        var year = DateTime.UtcNow.Year;
        var seq = await _contractRepo.GetNextSequenceAsync(year);
        var code = $"FC-{year}-{seq:D3}";

        //Get package selection info from application to determine duration and royalty rate
        var packageSelection = await _packageSelectRepo.GetPackageByApplicationId(dto.ApplicationId);
        if (packageSelection == null)
            return ApiResponse<ContractResponse>.Fail("Package selection not found for this application");

        var application = await _applicationRepo.GetApplicationByIdAsync(dto.ApplicationId);
        if (application == null)
            return ApiResponse<ContractResponse>.Fail("Application not found");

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
            CreatedAt = DateTime.UtcNow
        };

        await _contractRepo.CreateContractAsync(contract);

        // Generate PDF contract & Upload to Cloudinary
        try
        {
            var pdfBytes = await _pdfGeneratorService.GenerateContractPdfAsync(contract.Id);
            using var pdfStream = new MemoryStream(pdfBytes);
            var fileName = $"contract_{contract.Code}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
            var pdfUrl = await _imageStorageService.UploadImageAsync(pdfStream, fileName, "application/pdf");

            // Update contract with PDF URL
            contract.ContractFileUrl = pdfUrl;
            await _contractRepo.UpdateContractAsync(contract);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating PDF: {ex.Message}");
        }

        // Send email notification to Franchisee
        try
        {
            await _emailService.SendContractNotificationAsync(
                franchisee.Email,
                franchisee.FullName,
                contract.Code,
                contract.RoyaltyRate,
                contract.StartDate,
                contract.EndDate,
                contract.Region,
                contract.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending email: {ex.Message}");
        }

        var response = new ContractResponse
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
        };

        return ApiResponse<ContractResponse>.Success(response, "Contract created successfully");
    }
}
