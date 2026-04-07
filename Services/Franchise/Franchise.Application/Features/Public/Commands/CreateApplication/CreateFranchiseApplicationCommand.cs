using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Public.Commands.CreateApplication;

public class CreateFranchiseApplicationCommand : IRequest<ApiResponse<CreateFranchiseApplicationResponse>>
{
    public CreateFranchiseApplicationRequest Dto { get; set; }
    public CreateFranchiseApplicationCommand(CreateFranchiseApplicationRequest dto) => Dto = dto;
}

public class CreateFranchiseApplicationCommandHandler : IRequestHandler<CreateFranchiseApplicationCommand, ApiResponse<CreateFranchiseApplicationResponse>>
{
    private readonly IFranchiseApplicationRepository _applicationRepository;
    private readonly IEmailService _emailService;

    public CreateFranchiseApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepository,
        IEmailService emailService)
    {
        _applicationRepository = applicationRepository;
        _emailService = emailService;
    }

    public async Task<ApiResponse<CreateFranchiseApplicationResponse>> Handle(CreateFranchiseApplicationCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Dto.Email.Trim();

        var isEmailExists = await _applicationRepository.IsEmailExistsAsync(normalizedEmail);
        if (isEmailExists)
            throw new ApiException(ResponseError.EmailAlreadyExists);

        var year = DateTime.UtcNow.Year;
        var nextSeq = await _applicationRepository.GetNextSequenceAsync(year);
        var code = $"FA-{year}-{nextSeq:D3}";

        var application = new FranchiseApplication
        {
            Id = Guid.NewGuid(),
            Code = code,
            FullName = request.Dto.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = request.Dto.PhoneNumber.Trim(),
            NationalId = request.Dto.NationalId.Trim(),
            Address = request.Dto.Address.Trim(),
            BusinessExperience = request.Dto.BusinessExperience?.Trim(),
            ExpectedCapital = request.Dto.ExpectedCapital,
            PreferredRegion = request.Dto.PreferredRegion.Trim(),
            Status = ApplicationStatus.Submitted,
            CreatedAt = DateTime.UtcNow
        };

        await _applicationRepository.CreateApplicationAsync(application);

        try
        {
            await _emailService.PublishApplicationSubmittedAsync(application.Email, application.FullName, application.Code, application.Status.ToString());
        }
        catch
        {
            // Email publication is best-effort and should not block application creation.
        }

        return ApiResponse<CreateFranchiseApplicationResponse>.Success(new CreateFranchiseApplicationResponse
        {
            Code = application.Code,
            Status = application.Status.ToString(),
            CreatedAt = application.CreatedAt
        }, "Application submitted successfully");
    }
}
