namespace Payment.Application.Options
{
    public class VnPayOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string TmnCode { get; set; } = string.Empty;
        public string HashSecret { get; set; } = string.Empty;
        public string ReturnUrl { get; set; } = string.Empty;
    }
}
