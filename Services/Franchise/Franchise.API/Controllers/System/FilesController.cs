using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Infrastructure.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;

namespace Franchise.API.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        public class UploadImageRequest
        {
            public IFormFile File { get; set; } = null!;
        }

        public class UploadImagesRequest
        {
            public List<IFormFile> Files { get; set; } = new();
        }

        public class UploadSignedContractPdfRequest
        {
            public Guid ContractId { get; set; }
            public IFormFile File { get; set; } = null!;
        }

        private readonly ICloudinaryService _imageStorage;
        private readonly IFranchiseContractRepository _contractRepository;
        private readonly IFranchiseeRepository _franchiseeRepository;
        private readonly IFranchiseApplicationRepository _applicationRepository;
        private readonly IEventBus _eventBus;
        private readonly CloudinarySettings _settings;

        public FilesController(
            ICloudinaryService imageStorage,
            IFranchiseContractRepository contractRepository,
            IFranchiseeRepository franchiseeRepository,
            IFranchiseApplicationRepository applicationRepository,
            IEventBus eventBus,
            IOptions<CloudinarySettings> options)
        {
            _imageStorage = imageStorage;
            _contractRepository = contractRepository;
            _franchiseeRepository = franchiseeRepository;
            _applicationRepository = applicationRepository;
            _eventBus = eventBus;
            _settings = options.Value;
        }

        /// <summary>
        /// Upload 1 ảnh lên Cloudinary, trả về URL (secure_url).
        /// </summary>
        [HttpPost("images")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImage([FromForm] UploadImageRequest request, CancellationToken cancellationToken)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "File is required" });
            }

            if (file.Length > _settings.MaxFileSizeBytes)
            {
                return BadRequest(new { message = $"File is too large. Max allowed is {_settings.MaxFileSizeBytes} bytes" });
            }

            if (string.IsNullOrWhiteSpace(_settings.CloudName) ||
                string.IsNullOrWhiteSpace(_settings.ApiKey) ||
                string.IsNullOrWhiteSpace(_settings.ApiSecret))
            {
                return StatusCode(500, new { message = "Cloudinary is not configured. Please set Cloudinary settings." });
            }

            if (file.ContentType == null || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Only image files are allowed" });
            }

            try
            {
                await using var stream = file.OpenReadStream();
                var url = await _imageStorage.UploadImageAsync(stream, file.FileName, file.ContentType, cancellationToken);

                return Ok(new { url });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Upload nhiều ảnh lên Cloudinary, trả về list URL.
        /// </summary>
        [HttpPost("images/batch")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImages([FromForm] UploadImagesRequest request, CancellationToken cancellationToken)
        {
            var files = request.Files;

            if (files == null || files.Count == 0)
            {
                return BadRequest(new { message = "Files are required" });
            }

            if (string.IsNullOrWhiteSpace(_settings.CloudName) ||
                string.IsNullOrWhiteSpace(_settings.ApiKey) ||
                string.IsNullOrWhiteSpace(_settings.ApiSecret))
            {
                return StatusCode(500, new { message = "Cloudinary is not configured. Please set Cloudinary settings." });
            }

            var urls = new List<string>();

            foreach (var file in files)
            {
                if (file == null || file.Length == 0) continue;

                if (file.Length > _settings.MaxFileSizeBytes)
                {
                    return BadRequest(new { message = $"A file is too large. Max allowed is {_settings.MaxFileSizeBytes} bytes" });
                }

                if (file.ContentType == null || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { message = "Only image files are allowed" });
                }

                try
                {
                    await using var stream = file.OpenReadStream();
                    var url = await _imageStorage.UploadImageAsync(stream, file.FileName, file.ContentType, cancellationToken);
                    urls.Add(url);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message });
                }
            }

            if (urls.Count == 0)
            {
                return BadRequest(new { message = "No valid files were uploaded" });
            }

            return Ok(new { urls });
        }

        /// <summary>
        /// Franchisee upload file PDF đã ký và lưu vào SignedContractFileUrl.
        /// Chỉ cho phép khi hợp đồng đang ở trạng thái Sent.
        /// Sau khi upload thành công → tự động trigger tạo tài khoản IAM và tạo Store.
        /// </summary>
        [HttpPost("contracts/signed-pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadSignedContractPdf([FromForm] UploadSignedContractPdfRequest request, CancellationToken cancellationToken)
        {
            if (request.ContractId == Guid.Empty)
            {
                return BadRequest(new { message = "ContractId is required" });
            }

            var file = request.File;
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "PDF file is required" });
            }

            if (file.Length > _settings.MaxFileSizeBytes)
            {
                return BadRequest(new { message = $"File is too large. Max allowed is {_settings.MaxFileSizeBytes} bytes" });
            }

            if (string.IsNullOrWhiteSpace(_settings.CloudName) ||
                string.IsNullOrWhiteSpace(_settings.ApiKey) ||
                string.IsNullOrWhiteSpace(_settings.ApiSecret))
            {
                return StatusCode(500, new { message = "Cloudinary is not configured. Please set Cloudinary settings." });
            }

            var isPdf =
                string.Equals(file.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase) ||
                file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

            if (!isPdf)
            {
                return BadRequest(new { message = "Only PDF files are allowed" });
            }

            var contract = await _contractRepository.GetContractByIdAsync(request.ContractId);
            if (contract == null)
            {
                return NotFound(new { message = "Contract not found" });
            }

            // Chỉ cho phép upload khi hợp đồng đang ở trạng thái Sent.
            // FranchiseeSigned trở đi → đã ký, không cho phép upload lại.
            if (contract.Status != Franchise.Domain.Enums.ContractStatus.Sent)
            {
                var msg = contract.Status == Franchise.Domain.Enums.ContractStatus.FranchiseeSigned
                    ? "Bạn đã nộp bản ký rồi. Hệ thống không cho phép gửi lại."
                    : "Hợp đồng không ở trạng thái đang chờ ký (Sent). Không thể tải lên file mới.";
                return Conflict(new { message = msg });
            }

            try
            {
                await using var stream = file.OpenReadStream();
                var newUrl = await _imageStorage.UploadImageAsync(stream, file.FileName, "application/pdf", cancellationToken);

                // Lưu SignedContractFileUrl và đổi status → FranchiseeSigned
                contract.SignedContractFileUrl = newUrl;
                contract.Status = Franchise.Domain.Enums.ContractStatus.FranchiseeSigned;
                await _contractRepository.UpdateContractAsync(contract);

                // Lấy thông tin Franchisee
                var franchisee = contract.Franchisee
                    ?? await _franchiseeRepository.GetFranchiseeByIdAsync(contract.FranchiseeId);

                if (franchisee != null)
                {
                    // Lấy SiteInspection để có Area, AddressLine
                    var application = franchisee.ApplicationId != Guid.Empty
                        ? await _applicationRepository.GetApplicationByIdAsync(franchisee.ApplicationId)
                        : null;
                    var siteInspection = application != null
                        ? await _applicationRepository.GetSiteInspectionByApplicationIdAsync(application.Id)
                        : null;

                    // Event 1: IAM tạo user + UserRole + FranchiseeProfile (có phone, nationalId)
                    var contractSignedEvent = new FranchiseContractSignedIntegrationEvent
                    {
                        ContractId      = contract.Id,
                        FranchiseeId    = contract.FranchiseeId,
                        FranchiseeName  = franchisee.FullName,
                        FranchiseeEmail = franchisee.Email,
                        PhoneNumber     = franchisee.PhoneNumber,
                        NationalId      = franchisee.NationalId,
                        SignedAtUtc     = DateTime.UtcNow
                    };
                    await _eventBus.PublishAsync(contractSignedEvent);

                    // Event 2: Inventory tạo Store (có address, area, phone, email)
                    var storeCreationEvent = new FranchiseStoreCreationRequestedIntegrationEvent
                    {
                        ContractId        = contract.Id,
                        FranchiseeId      = contract.FranchiseeId,
                        FranchiseeName    = franchisee.FullName,
                        Region            = contract.Region,
                        AddressLine       = siteInspection?.AddressLine ?? string.Empty,
                        City              = siteInspection?.City ?? string.Empty,
                        Area              = siteInspection?.Area ?? 0,
                        Phone             = franchisee.PhoneNumber,
                        Email             = franchisee.Email,
                        ContractStartDate = contract.StartDate,
                        ContractEndDate   = contract.EndDate
                    };
                    await _eventBus.PublishAsync(storeCreationEvent);
                }

                return Ok(new
                {
                    contractId = contract.Id,
                    signedContractFileUrl = newUrl,
                    message = "Signed PDF uploaded successfully. Hệ thống đang khởi tạo tài khoản và cửa hàng cho bạn."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
