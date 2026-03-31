using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.AdminSignContract;

public class AdminSignContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }
    public Guid AdminId { get; set; }
    public AdminSignContractRequest Dto { get; set; }

    public AdminSignContractCommand(Guid contractId, Guid adminId, AdminSignContractRequest dto)
    {
        ContractId = contractId;
        AdminId    = adminId;
        Dto        = dto;
    }
}

public class AdminSignContractCommandHandler : IRequestHandler<AdminSignContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public AdminSignContractCommandHandler(
        IFranchiseContractRepository contractRepo,
        IFranchiseApplicationRepository applicationRepo)
    {
        _contractRepo    = contractRepo;
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<string>> Handle(AdminSignContractCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.SignatureData))
            throw new ApiException(ResponseError.SignatureDataRequired);

        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        if (contract.Status is not ContractStatus.FranchiseeSigned and not ContractStatus.Sent)
            throw new ApiException(ResponseError.ContractNotInFranchiseeSignedStatus);

        contract.AdminSignedAt      = DateTime.UtcNow;
        contract.AdminSignatureData = request.Dto.SignatureData;
        contract.SignedBy           = request.AdminId;
        contract.Status             = ContractStatus.FullySigned;
        await _contractRepo.UpdateContractAsync(contract);

        await _applicationRepo.UpdateApplicationStatusAsync(
            contract.Franchisee.ApplicationId, ApplicationStatus.Contracted, request.AdminId);

        return ApiResponse<string>.Success("Contract fully signed successfully");
    }
}
