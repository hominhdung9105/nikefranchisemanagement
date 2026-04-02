using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.GuestContracts.Queries.GetGuestContract;

public record GetGuestContractQuery(Guid ContractId, string AccessToken) : IRequest<ApiResponse<GuestContractAccessResponseDto>>;

public class GetGuestContractQueryHandler : IRequestHandler<GetGuestContractQuery, ApiResponse<GuestContractAccessResponseDto>>
{
    private readonly IFranchiseContractRepository _contractRepository;
    private readonly IContractAccessTokenService _contractAccessTokenService;

    public GetGuestContractQueryHandler(
        IFranchiseContractRepository contractRepository,
        IContractAccessTokenService contractAccessTokenService)
    {
        _contractRepository = contractRepository;
        _contractAccessTokenService = contractAccessTokenService;
    }

    public async Task<ApiResponse<GuestContractAccessResponseDto>> Handle(GetGuestContractQuery request, CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetContractByIdAsync(request.ContractId);
        if (contract == null)
            throw new ApiException(ResponseError.ContractNotFound);

        EnsureTokenIsValid(request.AccessToken, contract);

        return ApiResponse<GuestContractAccessResponseDto>.Success(new GuestContractAccessResponseDto
        {
            Id = contract.Id,
            Code = contract.Code,
            Status = contract.Status.ToString(),
            ContractFileUrl = contract.ContractFileUrl,
            SigningTokenExpiresAt = contract.SigningTokenExpiresAt,
            RecipientEmailMasked = MaskEmail(contract.Franchisee.Email),
            RequiresOtpVerification = true
        });
    }

    private void EnsureTokenIsValid(string token, Franchise.Domain.Entities.FranchiseContract contract)
    {
        if (contract.SigningTokenUsedAt.HasValue)
            throw new ApiException(ResponseError.ContractAlreadySigned);

        if (!contract.SigningTokenExpiresAt.HasValue || contract.SigningTokenExpiresAt <= DateTime.UtcNow)
            throw new ApiException(ResponseError.TokenExpired);

        if (!_contractAccessTokenService.TryValidateContractAccessToken(
                token,
                contract.Id,
                contract.SigningTokenId,
                contract.SigningTokenExpiresAt.Value))
        {
            throw new ApiException(ResponseError.Unauthorized);
        }
    }

    private static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return string.Empty;

        var atIndex = email.IndexOf('@');
        if (atIndex <= 1 || atIndex == email.Length - 1)
            return email;

        var localPart = email[..atIndex];
        var domainPart = email[atIndex..];
        var visiblePrefixLength = Math.Min(2, localPart.Length);
        var visiblePrefix = localPart[..visiblePrefixLength];

        return $"{visiblePrefix}{new string('*', Math.Max(1, localPart.Length - visiblePrefixLength))}{domainPart}";
    }
}
