using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;

namespace Franchise.Application.Features.AdminFranchise.Commands.AdminSignContract;

public class AdminSignContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }
    public Guid AdminId { get; set; }
    public AdminSignContractRequest Dto { get; set; }

    public AdminSignContractCommand(Guid contractId, Guid adminId, AdminSignContractRequest dto)
    {
        ContractId = contractId;
        AdminId = adminId;
        Dto = dto;
    }
}

public class AdminSignContractCommandHandler : IRequestHandler<AdminSignContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IEventBus _eventBus;

    public AdminSignContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        IFranchiseApplicationRepository applicationRepo,
        IFranchiseeRepository franchiseeRepo,
        IEventBus eventBus)
    {
        _contractRepo = contractRepo;
        _applicationRepo = applicationRepo;
        _franchiseeRepo = franchiseeRepo;
        _eventBus = eventBus;
    }

    public async Task<ApiResponse<string>> Handle(AdminSignContractCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.SignatureData))
            return ApiResponse<string>.Fail("signatureData is required");

        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            return ApiResponse<string>.Fail("Contract not found");

        if (contract.Status != ContractStatus.FranchiseeSigned)
            return ApiResponse<string>.Fail("Contract must be in FranchiseeSigned status before admin can sign");

        contract.AdminSignedAt = DateTime.UtcNow;
        contract.AdminSignatureData = request.Dto.SignatureData;
        contract.SignedBy = request.AdminId;
        contract.Status = ContractStatus.FullySigned;
        await _contractRepo.UpdateContractAsync(contract);

        // Update application status → Contracted
        await _applicationRepo.UpdateApplicationStatusAsync(
            contract.Franchisee.ApplicationId,
            ApplicationStatus.Contracted,
            request.AdminId);

        var franchiseeDetail = contract.Franchisee ?? await _franchiseeRepo.GetFranchiseeByIdAsync(contract.FranchiseeId);

        // Publish Event to RabbitMQ so IAM Service can pick it up and create user
        var contractSignedEvent = new FranchiseContractSignedIntegrationEvent
        {
            ContractId = contract.Id,
            FranchiseeId = contract.FranchiseeId,
            FranchiseeName = franchiseeDetail?.FullName ?? string.Empty,
            FranchiseeEmail = franchiseeDetail?.Email ?? string.Empty,
            SignedAtUtc = DateTime.UtcNow
        };

        await _eventBus.PublishAsync(contractSignedEvent);

        return ApiResponse<string>.Success("Contract fully signed successfully");
    }
}
