using Shared.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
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

        // Gửi email thông báo (nếu franchisee tồn tại)
        var franchisee = contract.Franchisee;
        if (franchisee != null)
        {
            await _emailService.SendAsync(
                franchisee.Email,
                "Hợp đồng nhượng quyền đã được chuẩn bị sẵn sàng",
                $"<p>Chào {franchisee.FullName},</p><p>Hợp đồng <strong>{contract.Code}</strong> đã sẵn sàng để bạn ký. Vui lòng đăng nhập hệ thống để xem và ký hợp đồng.</p>");
        }

        return ApiResponse<string>.Success("Contract sent successfully");
    }
}
