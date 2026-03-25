//using Shared.Common;
//using Franchise.Application.Interface.Repositories;
//using Franchise.Domain.Enums;
//using MediatR;
//using Shared.Common.Exceptions;

//namespace Franchise.Application.Features.Franchisee.Commands.FranchiseeSignContract;

//public class FranchiseeSignContractCommand : IRequest<ApiResponse<string>>
//{
//    public Guid ContractId { get; set; }
//    public Guid FranchiseeId { get; set; }
//    public SignContractRequest Dto { get; set; }

//    public FranchiseeSignContractCommand(Guid contractId, Guid franchiseeId, SignContractRequest dto)
//    {
//        ContractId   = contractId;
//        FranchiseeId = franchiseeId;
//        Dto          = dto;
//    }
//}

//public class FranchiseeSignContractCommandHandler : IRequestHandler<FranchiseeSignContractCommand, ApiResponse<string>>
//{
//    private readonly IFranchiseContractRepository _contractRepo;

//    public FranchiseeSignContractCommandHandler(IFranchiseContractRepository contractRepo)
//        => _contractRepo = contractRepo;

//    public async Task<ApiResponse<string>> Handle(FranchiseeSignContractCommand request, CancellationToken cancellationToken)
//    {
//        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
//        if (contract == null)
//            throw new ApiException(ResponseError.ContractNotFound);

//        if (contract.FranchiseeId != request.FranchiseeId)
//            throw new ApiException(ResponseError.ContractNotBelongToFranchisee);

//        if (contract.Status != ContractStatus.Sent)
//            throw new ApiException(ResponseError.ContractNotInSentStatus);

//        if (string.IsNullOrEmpty(contract.SignedContractFileUrl))
//            throw new ApiException(ResponseError.SignedPdfRequired);

//        var updated = await _contractRepo.UpdateContractSignedByFranchiseeAsync(request.ContractId);
//        if (!updated)
//            throw new ApiException(ResponseError.ContractUpdateFailed);

//        return ApiResponse<string>.Success("Contract signed successfully");
//    }
//}
