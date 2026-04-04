using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Reporting.Application.Common.Interfaces.Services;
using Reporting.Infrastructure.IntegrationEventHandlers;
using Reporting.Infrastructure.Persistence;
using Reporting.Infrastructure.Services;
using Scalar.AspNetCore;
using Shared.Common.Extensions;
using Shared.Common.Security;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Extensions;
using Shared.IntegrationEvents.Events.Orders;

namespace Reporting.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddReportingHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddHealthChecks();

        builder.Services.AddDbContext<ReportingDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ReportingDatabase")));

        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services, builder.Configuration);
        ConfigureEventBus(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigureReportingPipelineAsync(this WebApplication app)
    {
        await ApplyMigrationsAndSeedAsync(app);

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        if (!app.Environment.IsDevelopment())
            app.UseHttpsRedirection();

        app.UseCors("AllowAll");
        app.UseGlobalResponseMiddleware();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health");
        app.UseReportingEventSubscriptions();

        return app;
    }

    public static WebApplication UseReportingEventSubscriptions(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("ReportingEventSubscriptions");

        try
        {
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
            eventBus.Subscribe<OrderCompletedIntegrationEvent, OrderCompletedIntegrationEventHandler>();
            logger.LogInformation("Reporting integration event subscriptions configured.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to configure reporting integration event subscriptions at startup.");
        }

        return app;
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection    = configuration.GetSection("JwtConfig");
        var publicKeyPath = jwtSection["PublicKeyPath"];

        if (string.IsNullOrEmpty(publicKeyPath))
            throw new Exception("JwtConfig:PublicKeyPath is not configured.");

        if (!File.Exists(publicKeyPath))
            throw new Exception($"Public key not found at: {publicKeyPath}");

        var rsa = RSA.Create();
        rsa.ImportFromPem(File.ReadAllText(publicKeyPath));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer           = true,
                ValidateAudience         = true,
                ValidateLifetime         = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer              = jwtSection["Issuer"],
                ValidAudience            = jwtSection["Audience"],
                IssuerSigningKey         = new RsaSecurityKey(rsa),
                RoleClaimType            = System.Security.Claims.ClaimTypes.Role
            };
        });

        services.AddAuthorization();
    }

    private static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IManagerDashboardService, ManagerDashboardService>();
        services.AddScoped<IFranchiseeDashboardService, FranchiseeDashboardService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<OrderCompletedIntegrationEventHandler>();
        services.AddScoped<InternalApiKeyFilter>();

        services.AddHttpClient<IReportingIntegrationService, ReportingIntegrationService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5003");
            client.Timeout     = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();
    }

    private static void ConfigureEventBus(IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
        services.AddEventBus(rabbitMqHost);
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
        await db.Database.MigrateAsync();

        var seeder = new DataSeeder(db);
        await seeder.SeedAsync();
    }
}
