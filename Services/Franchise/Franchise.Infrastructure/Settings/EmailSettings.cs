namespace Franchise.Infrastructure.Settings;

public class EmailSettings
{
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Nike Franchise System";
    public string FrontendUrl { get; set; } = string.Empty;
    public string ContractSigningPath { get; set; } = "/contracts/sign";
    public int ContractAccessTokenHours { get; set; } = 24;
}
