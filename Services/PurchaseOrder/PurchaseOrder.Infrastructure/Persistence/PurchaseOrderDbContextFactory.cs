using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PurchaseOrder.Infrastructure.Persistence;

public class PurchaseOrderDbContextFactory : IDesignTimeDbContextFactory<PurchaseOrderDbContext>
{
    public PurchaseOrderDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PurchaseOrderDbContext>();
        optionsBuilder.UseSqlServer(LoadConnectionString("PurchaseOrder.API", "PurchaseOrderDatabase"));
        return new PurchaseOrderDbContext(optionsBuilder.Options);
    }

    private static string LoadConnectionString(string apiProjectName, string connectionStringName)
    {
        var environmentOverride = Environment.GetEnvironmentVariable($"ConnectionStrings__{connectionStringName}");
        if (!string.IsNullOrWhiteSpace(environmentOverride))
        {
            return environmentOverride;
        }

        var apiProjectPath = ResolveApiProjectPath(apiProjectName);
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        foreach (var fileName in new[] { "appsettings.json", $"appsettings.{environment}.json" })
        {
            var filePath = Path.Combine(apiProjectPath, fileName);
            if (!File.Exists(filePath))
            {
                continue;
            }

            var json = File.ReadAllText(filePath);
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { AllowTrailingCommas = true });
            if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings) &&
                connectionStrings.TryGetProperty(connectionStringName, out var connectionStringElement))
            {
                var value = connectionStringElement.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }

        throw new InvalidOperationException($"Connection string '{connectionStringName}' was not found for {apiProjectName}.");
    }

    private static string ResolveApiProjectPath(string apiProjectName)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var candidatePaths = new[]
        {
            Path.Combine(currentDirectory, "..", apiProjectName),
            Path.Combine(currentDirectory, "..", "..", apiProjectName),
            Path.Combine(currentDirectory, "Services", apiProjectName.Split('.')[0], apiProjectName),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", apiProjectName)
        };

        foreach (var candidate in candidatePaths)
        {
            var fullPath = Path.GetFullPath(candidate);
            if (File.Exists(Path.Combine(fullPath, "appsettings.json")))
            {
                return fullPath;
            }
        }

        throw new DirectoryNotFoundException($"Could not locate {apiProjectName} directory for design-time configuration.");
    }
}
