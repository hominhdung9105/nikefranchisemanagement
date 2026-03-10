using Franchise.Application.Common;
using Franchise.Application.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using System.Text;

namespace Franchise.Application.Services
{
    public class PublicFranchiseService : IPublicFranchiseService
    {
        private readonly IFranchiseApplicationRepository _applicationRepository;
        private readonly IEmailService _emailService;

        public PublicFranchiseService(
            IFranchiseApplicationRepository applicationRepository,
            IEmailService emailService)
        {
            _applicationRepository = applicationRepository;
            _emailService = emailService;
        }

        public async Task<ApiResponse<CreateFranchiseApplicationResponse>> CreateApplicationAsync(CreateFranchiseApplicationRequest request)
        {
            var isEmailExists = await _applicationRepository.IsEmailExistsAsync(request.Email);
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
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                NationalId = request.NationalId.Trim(),
                Address = request.Address.Trim(),
                BusinessExperience = request.BusinessExperience?.Trim(),
                ExpectedCapital = request.ExpectedCapital,
                PreferredRegion = request.PreferredRegion.Trim(),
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
}
