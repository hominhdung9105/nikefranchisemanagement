using System.Security.Cryptography;
using Franchise.Application.IntegrationEventHandlers;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Infrastructure.Settings;
using Franchise.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Extensions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.Orders;
using Shared.IntegrationEvents.Events.IAM;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Franchise.Infrastructure.Repositories;
using Franchise.Infrastructure.Services;
using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.API.Services;
using Shared.Common.Extensions;
using Shared.Common.Security;

namespace Franchise.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddFranchiseHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        builder.Services.AddControllers();
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var validationError = ResponseError.ValidationFailed.GetAttr();
                var messages = context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? validationError.Message : e.ErrorMessage)
                    .Distinct()
                    .ToList();

                return new BadRequestObjectResult(new ApiResponse<object>
                {
                    Succeeded = false,
                    Code = validationError.Code,
                    Message = messages.Count > 0 ? string.Join(" ", messages) : validationError.Message
                });
            };
        });
        builder.Services.AddOpenApi();
        builder.Services.AddDataProtection();
        builder.Services.AddHealthChecks();

        builder.Services.AddDbContext<FranchiseDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("FranchiseDatabase")));

        ConfigureOptions(builder.Services, builder.Configuration);
        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services, builder.Configuration);
        ConfigureEventBus(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigureFranchisePipelineAsync(this WebApplication app)
    {
        await ApplyMigrationsAndSeedAsync(app);

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseCors("AllowAll");
        app.UseGlobalResponseMiddleware();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health");
        app.UseFranchiseEventSubscriptions();

        return app;
    }

    public static WebApplication UseFranchiseEventSubscriptions(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("FranchiseEventSubscriptions");

        try
        {
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
            eventBus.Subscribe<OrderCompletedIntegrationEvent, OrderCompletedIntegrationEventHandler>();
            eventBus.Subscribe<FranchiseeUserCreatedIntegrationEvent, FranchiseeUserCreatedIntegrationEventHandler>();
            eventBus.Subscribe<FranchiseApplicationApprovedIntegrationEvent, FranchiseApplicationApprovedIntegrationEventHandler>();
            logger.LogInformation("Franchise integration event subscriptions configured.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to configure franchise integration event subscriptions at startup.");
            throw;
        }

        return app;
    }

    private static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IFranchiseApplicationRepository, FranchiseApplicationRepository>();
        services.AddScoped<IFranchiseeRepository, FranchiseeRepository>();
        services.AddScoped<IFranchisePackageRepository, FranchisePackageRepository>();
        services.AddScoped<IFranchiseContractRepository, FranchiseContractRepository>();
        services.AddScoped<IRoyaltyTransactionRepository, RoyaltyTransactionRepository>();
        services.AddScoped<ISiteInspectionRepository, SiteInspectionRepository>();
        services.AddScoped<IPackageSelectionRepository, PackageSelectRepository>();
        services.AddScoped<IConstructionProgressRepository, ConstructionProgressRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();


        services.AddScoped<IOrderRoyaltyIntegrationService, OrderRoyaltyIntegrationService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddSingleton<IContractAccessTokenService, ContractAccessTokenService>();
        services.AddSingleton<IContractSigningOtpService, ContractSigningOtpService>();
        services.AddScoped<ICloudinaryService, CloudinaryImageStorageService>();
        services.AddScoped<IImageStorageService, CloudinaryImageStorageService>();
        services.AddScoped<IFranchisePackageService, FranchisePackageService>();
        services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();
        services.AddScoped<OrderCompletedIntegrationEventHandler>();
        services.AddScoped<FranchiseeUserCreatedIntegrationEventHandler>();
        services.AddScoped<FranchiseApplicationApprovedIntegrationEventHandler>();
        services.AddScoped<InternalApiKeyFilter>();
        services.AddHostedService<ContractExpiryHostedService>();

        services.AddMediatR(cfg => 
        {
            cfg.RegisterServicesFromAssembly(typeof(OrderCompletedIntegrationEventHandler).Assembly);
        });

        services.AddHttpClient<IFranchiseIntegrationService, FranchiseIntegrationService>(client =>
        {
            var apiGatewayUrl = configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5003";
            client.BaseAddress = new Uri(apiGatewayUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();

        services.AddHttpClient<IProfileServiceClient, ProfileServiceClient>(client =>
        {
            var profileUrl = configuration["Services:Profile"] ?? "http://localhost:5012";
            client.BaseAddress = new Uri(profileUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();
    }

    private static void ConfigureEventBus(IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
        services.AddEventBus(rabbitMqHost);
    }

    private static void ConfigureOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

        services.Configure<CloudinarySettings>(options =>
        {
            configuration.GetSection("Cloudinary").Bind(options);

            options.CloudName = !string.IsNullOrWhiteSpace(options.CloudName)
                ? options.CloudName
                : Environment.GetEnvironmentVariable("Cloudinary__CloudName")
                    ?? Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME")
                    ?? string.Empty;

            options.ApiKey = !string.IsNullOrWhiteSpace(options.ApiKey)
                ? options.ApiKey
                : Environment.GetEnvironmentVariable("Cloudinary__ApiKey")
                    ?? Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY")
                    ?? string.Empty;

            options.ApiSecret = !string.IsNullOrWhiteSpace(options.ApiSecret)
                ? options.ApiSecret
                : Environment.GetEnvironmentVariable("Cloudinary__ApiSecret")
                    ?? Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET")
                    ?? string.Empty;

            if (string.IsNullOrWhiteSpace(options.Folder))
            {
                options.Folder = "nike-franchise";
            }

            if (options.MaxFileSizeBytes <= 0)
            {
                options.MaxFileSizeBytes = 10 * 1024 * 1024;
            }
        });
    }

    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtConfig");
        var publicKeyPath = jwtSection["PublicKeyPath"];

        if (string.IsNullOrEmpty(publicKeyPath))
        {
            throw new InvalidOperationException("Jwt:PublicKeyPath is not configured.");
        }

        if (!File.Exists(publicKeyPath))
        {
            throw new InvalidOperationException($"Public key not found at: {publicKeyPath}");
        }

        var publicKeyPem = File.ReadAllText(publicKeyPath);
        var rsa = RSA.Create();
        rsa.ImportFromPem(publicKeyPem);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSection["Issuer"],
                ValidAudience = jwtSection["Audience"],
                IssuerSigningKey = new RsaSecurityKey(rsa)
            };
        });

        services.AddAuthorization();
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FranchiseDbContext>();
        await db.Database.MigrateAsync();

        var seeder = new DataSeeder(db);
        await seeder.SeedAsync();
    }
}

