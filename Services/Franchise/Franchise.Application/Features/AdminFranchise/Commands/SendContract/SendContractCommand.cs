using Franchise.Application.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.AdminFranchise.Commands.SendContract;

public class SendContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }

    public SendContractCommand(Guid contractId)
    {
        ContractId = contractId;
    }
}

public class SendContractCommandHandler : IRequestHandler<SendContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IEmailService _emailService;

    public SendContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        IFranchiseeRepository franchiseeRepo,
        IEmailService emailService)
    {
        _contractRepo = contractRepo;
        _franchiseeRepo = franchiseeRepo;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(SendContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            return ApiResponse<string>.Fail("Contract not found");

        if (contract.Status != ContractStatus.Drafted)
            return ApiResponse<string>.Fail("Contract must be in Drafted status to be sent");

        contract.Status = ContractStatus.Sent;
        await _contractRepo.UpdateContractAsync(contract);

        var cF = contract.Franchisee ?? await _franchiseeRepo.GetFranchiseeByIdAsync(contract.FranchiseeId);
        if (cF != null && !string.IsNullOrEmpty(cF.Email))
        {
            await _emailService.SendContractNotificationAsync(
                cF.Email,
                cF.FullName,
                contract.Code,
                contract.RoyaltyRate,
                contract.StartDate,
                contract.EndDate,
                contract.Region,
                contract.Id);
        }

        return ApiResponse<string>.Success("Contract sent to franchisee successfully");
    }
}
