using Franchise.Application.Interface.Services;
using Franchise.Infrastructure.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.API.Controllers;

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

    public class UploadImageResponse
    {
        public string Url { get; set; } = string.Empty;
    }

    public class UploadImagesResponse
    {
        public List<string> Urls { get; set; } = new();
    }

    private readonly ICloudinaryService _imageStorage;
    private readonly CloudinarySettings _settings;
    private readonly ILogger<FilesController> _logger;

    public FilesController(
        ICloudinaryService imageStorage,
        IOptions<CloudinarySettings> options,
        ILogger<FilesController> logger)
    {
        _imageStorage = imageStorage;
        _settings = options.Value;
        _logger = logger;
    }

    [HttpPost("images")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage([FromForm] UploadImageRequest request, CancellationToken cancellationToken)
    {
        var file = request.File;
        ValidateCloudinarySettings();
        ValidateSingleImage(file, requireFile: true);

        try
        {
            await using var stream = file!.OpenReadStream();
            var url = await _imageStorage.UploadImageAsync(stream, file.FileName, file.ContentType, cancellationToken);

            return Ok(ApiResponse<UploadImageResponse>.Success(new UploadImageResponse
            {
                Url = url
            }));
        }
        catch (ApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload image to Cloudinary.");
            throw new ApiException(ResponseError.UploadFailed);
        }
    }

    [HttpPost("images/batch")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImages([FromForm] UploadImagesRequest request, CancellationToken cancellationToken)
    {
        var files = request.Files;
        if (files == null || files.Count == 0)
            throw new ApiException(ResponseError.FilesRequired);

        ValidateCloudinarySettings();

        var urls = new List<string>();

        foreach (var file in files)
        {
            if (file == null || file.Length == 0)
                continue;

            ValidateSingleImage(file, requireFile: false);

            try
            {
                await using var stream = file.OpenReadStream();
                var url = await _imageStorage.UploadImageAsync(stream, file.FileName, file.ContentType, cancellationToken);
                urls.Add(url);
            }
            catch (ApiException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload one of the images to Cloudinary.");
                throw new ApiException(ResponseError.UploadFailed);
            }
        }

        if (urls.Count == 0)
            throw new ApiException(ResponseError.NoValidFilesUploaded);

        return Ok(ApiResponse<UploadImagesResponse>.Success(new UploadImagesResponse
        {
            Urls = urls
        }));
    }

    private void ValidateCloudinarySettings()
    {
        if (string.IsNullOrWhiteSpace(_settings.CloudName) ||
            string.IsNullOrWhiteSpace(_settings.ApiKey) ||
            string.IsNullOrWhiteSpace(_settings.ApiSecret))
            throw new ApiException(ResponseError.CloudinaryNotConfigured);
    }

    private void ValidateSingleImage(IFormFile? file, bool requireFile)
    {
        if (requireFile && (file == null || file.Length == 0))
            throw new ApiException(ResponseError.FileRequired);

        if (file == null || file.Length == 0)
            return;

        if (file.Length > _settings.MaxFileSizeBytes)
            throw new ApiException(ResponseError.FileTooLarge);

        if (file.ContentType == null || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new ApiException(ResponseError.OnlyImageAllowed);
    }
}
