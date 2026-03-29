using Shared.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.SendContract;

public class SendContractCommand : IRequest<ApiResponse<string>>
{
    public Guid ContractId { get; set; }
    public SendContractCommand(Guid contractId) => ContractId = contractId;
}

public class SendContractCommandHandler : IRequestHandler<SendContractCommand, ApiResponse<string>>
{
    private readonly IFranchiseContractRepository _contractRepo;
    private readonly IEmailService _emailService;

    public SendContractCommandHandler(IFranchiseContractRepository contractRepo, IEmailService emailService)
    {
        _contractRepo = contractRepo;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(SendContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepo.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        var franchisee = contract.Franchisee;
        if (franchisee != null)
        {
            await _emailService.PublishContractSentAsync(franchisee.Email, franchisee.FullName, contract.Code);
        }

        return ApiResponse<string>.Success("Contract sent successfully");
    }
}
