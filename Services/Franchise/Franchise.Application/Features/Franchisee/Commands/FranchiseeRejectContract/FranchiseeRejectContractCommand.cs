using Shared.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Franchisee.Commands.FranchiseeRejectContract;

public class FranchiseeRejectContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }
    public Guid FranchiseeId { get; set; }
    public RejectContractRequest Dto { get; set; }

    public FranchiseeRejectContractCommand(Guid contractId, Guid franchiseeId, RejectContractRequest dto)
    {
        ContractId   = contractId;
        FranchiseeId = franchiseeId;
        Dto          = dto;
    }
}

public class FranchiseeRejectContractCommandHandler : IRequestHandler<FranchiseeRejectContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public FranchiseeRejectContractCommandHandler(IFranchiseContractRepository contractRepo)
        => _contractRepo = contractRepo;

    public async Task<ApiResponse<string>> Handle(FranchiseeRejectContractCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.RejectReason))
            throw new ApiException(ResponseError.RejectReasonRequired);

        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        if (contract.FranchiseeId != request.FranchiseeId)
            throw new ApiException(ResponseError.ContractNotBelongToFranchisee);

        if (contract.Status != ContractStatus.Sent)
            throw new ApiException(ResponseError.ContractNotInSentStatus);

        await _contractRepo.UpdateContractStatusAsync(request.ContractId, ContractStatus.Rejected, request.Dto.RejectReason);

        return ApiResponse<string>.Success("Contract rejected successfully");
    }
}
