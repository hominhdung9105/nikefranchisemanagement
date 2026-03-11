using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Franchise.API.Options;
using Franchise.Application.Interface.Services;
using Microsoft.Extensions.Options;

namespace Franchise.API.Services
{
    public class CloudinaryImageStorageService : IImageStorageService
    {
        private readonly CloudinarySettings _settings;

        public CloudinaryImageStorageService(IOptions<CloudinarySettings> options)
        {
            _settings = options.Value;
        }

        public async Task<string> UploadImageAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.CloudName) ||
                string.IsNullOrWhiteSpace(_settings.ApiKey) ||
                string.IsNullOrWhiteSpace(_settings.ApiSecret))
            {
                throw new InvalidOperationException(
                    "Cloudinary is not configured. Please set Cloudinary:CloudName, Cloudinary:ApiKey, Cloudinary:ApiSecret in appsettings or environment variables.");
            }

            var account = new Account(_settings.CloudName, _settings.ApiKey, _settings.ApiSecret);
            var cloudinary = new Cloudinary(account)
            {
                Api = { Secure = true }
            };

            // Use RawUploadParams for non-image files like PDFs
            if (contentType == "application/pdf" || fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                var rawUploadParams = new RawUploadParams
                {
                    File = new FileDescription(fileName, fileStream),
                    Folder = _settings.Folder,
                    UseFilename = true,
                    UniqueFilename = true,
                    Overwrite = false
                };

                var rawResult = await cloudinary.UploadAsync(rawUploadParams);

                if (rawResult.StatusCode is not System.Net.HttpStatusCode.OK and not System.Net.HttpStatusCode.Created)
                {
                    throw new InvalidOperationException(rawResult.Error?.Message ?? "Cloudinary upload failed");
                }

                var rawUrl = rawResult.SecureUrl?.ToString();
                if (string.IsNullOrWhiteSpace(rawUrl))
                {
                    throw new InvalidOperationException("Cloudinary did not return a secure URL");
                }

                return rawUrl;
            }

            // Use ImageUploadParams for image files
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileStream),
                Folder = _settings.Folder,
                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            var result = await cloudinary.UploadAsync(uploadParams, cancellationToken);

            if (result.StatusCode is not System.Net.HttpStatusCode.OK and not System.Net.HttpStatusCode.Created)
            {
                throw new InvalidOperationException(result.Error?.Message ?? "Cloudinary upload failed");
            }

            var url = result.SecureUrl?.ToString();
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new InvalidOperationException("Cloudinary did not return a secure URL");
            }

            return url;
        }
    }
}

