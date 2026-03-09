namespace Franchise.API.Options
{
    public class CloudinarySettings
    {
        public string CloudName { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string ApiSecret { get; set; } = string.Empty;

        public string Folder { get; set; } = "nike-franchise";
        public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024; // 10MB
    }
}

