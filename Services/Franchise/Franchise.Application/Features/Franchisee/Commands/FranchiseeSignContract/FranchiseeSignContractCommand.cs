using Franchise.Application.Common;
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
        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            return ApiResponse<string>.Fail("Contract not found");

        if (contract.FranchiseeId != request.FranchiseeId)
            return ApiResponse<string>.Fail("Contract does not belong to this franchisee");

        if (contract.Status != ContractStatus.Sent)
            return ApiResponse<string>.Fail("Contract status is not Sent. Cannot sign.");

        // Validate: phải upload file đã ký trước khi xác nhận
        if (string.IsNullOrEmpty(contract.SignedContractFileUrl))
            return ApiResponse<string>.Fail("Bạn chưa tải lên file PDF đã ký. Vui lòng hoàn thành bước upload trước khi xác nhận.");

        var updated = await _contractRepo.UpdateContractSignedByFranchiseeAsync(request.ContractId);
        if (!updated)
            return ApiResponse<string>.Fail("Không thể cập nhật hợp đồng. Vui lòng thử lại.");

        return ApiResponse<string>.Success("Contract signed successfully");
    }
}
