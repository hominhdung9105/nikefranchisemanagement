using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.TerminateContract;

public class TerminateContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; }
    public Guid AdminId { get; }

    public TerminateContractCommand(Guid contractId, Guid adminId)
    {
        ContractId = contractId;
        AdminId = adminId;
    }
}

public class TerminateContractCommandHandler : IRequestHandler<TerminateContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IFranchiseeRepository _franchiseeRepo;

    public TerminateContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        IFranchiseeRepository franchiseeRepo)
    {
        _contractRepo = contractRepo;
        _franchiseeRepo = franchiseeRepo;
    }

    public async Task<ApiResponse<string>> Handle(TerminateContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        if (contract.Status != ContractStatus.FullySigned)
            throw new ApiException(ResponseError.ContractNotInFullySignedStatus);

        await _contractRepo.UpdateContractStatusAsync(request.ContractId, ContractStatus.Terminated);
        await _franchiseeRepo.UpdateStatusAsync(contract.FranchiseeId, FranchiseeStatus.Terminated);

        return ApiResponse<string>.Success("Contract terminated successfully");
    }
}

