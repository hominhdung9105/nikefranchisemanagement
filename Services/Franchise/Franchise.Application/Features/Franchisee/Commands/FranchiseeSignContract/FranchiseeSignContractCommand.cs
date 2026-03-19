using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Commands.FranchiseeSignContract;

public class FranchiseeSignContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }
    public Guid FranchiseeId { get; set; }
    public SignContractRequest Dto { get; set; }

    public FranchiseeSignContractCommand(Guid contractId, Guid franchiseeId, SignContractRequest dto)
    {
        ContractId = contractId;
        FranchiseeId = franchiseeId;
        Dto = dto;
    }
}

public class FranchiseeSignContractCommandHandler : IRequestHandler<FranchiseeSignContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;

    public FranchiseeSignContractCommandHandler(IFranchiseContractRepository contractRepo)
    {
        _contractRepo = contractRepo;
    }

    public async Task<ApiResponse<string>> Handle(FranchiseeSignContractCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.SignatureData))
            return ApiResponse<string>.Fail("Signature data is required");

        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            return ApiResponse<string>.Fail("Contract not found");

        if (contract.Status != ContractStatus.Sent)
            return ApiResponse<string>.Fail("Contract status is not Sent. Cannot sign.");

        await _contractRepo.UpdateContractSignedByFranchiseeAsync(request.ContractId, request.Dto.SignatureData);

        return ApiResponse<string>.Success("Contract signed successfully");
    }
}
