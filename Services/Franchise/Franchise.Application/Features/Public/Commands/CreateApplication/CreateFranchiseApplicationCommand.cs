using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;
using System.Text;

namespace Franchise.Application.Features.Public.Commands.CreateApplication;

public class CreateFranchiseApplicationCommand : IRequest<ApiResponse<CreateFranchiseApplicationResponse>>
{
    public CreateFranchiseApplicationRequest Dto { get; set; }

    public CreateFranchiseApplicationCommand(CreateFranchiseApplicationRequest dto)
    {
        Dto = dto;
    }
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
        var isEmailExists = await _applicationRepository.IsEmailExistsAsync(request.Dto.Email);
        if (isEmailExists)
        {
            return ApiResponse<CreateFranchiseApplicationResponse>.Fail("Email already exists");
        }

        var year = DateTime.UtcNow.Year;
        var nextSeq = await _applicationRepository.GetNextSequenceAsync(year);
        var code = $"FA-{year}-{nextSeq:D3}";

        var application = new FranchiseApplication
        {
            Id = Guid.NewGuid(),
            Code = code,
            FullName = request.Dto.FullName.Trim(),
            Email = request.Dto.Email.Trim(),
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
        await SendConfirmationEmailAsync(application);

        var response = new CreateFranchiseApplicationResponse
        {
            Code = application.Code,
            Status = application.Status.ToString(),
            CreatedAt = application.CreatedAt
        };

        return ApiResponse<CreateFranchiseApplicationResponse>.Success(response, "Application submitted successfully");
    }

    private async Task SendConfirmationEmailAsync(FranchiseApplication application)
    {
        var subject = "[Franchise] Xác nhận nộp hồ sơ";
        var body = new StringBuilder()
            .Append("<p>Chào ").Append(application.FullName).Append(",</p>")
            .Append("<p>Chúng tôi đã nhận được hồ sơ đăng ký franchise của bạn.</p>")
            .Append("<p><strong>Mã hồ sơ:</strong> ").Append(application.Code).Append("</p>")
            .Append("<p><strong>Trạng thái:</strong> ").Append(application.Status).Append("</p>")
            .Append("<p>Đội ngũ tư vấn sẽ sớm liên hệ với bạn.</p>")
            .ToString();

        await _emailService.SendAsync(application.Email, subject, body);
    }
}
