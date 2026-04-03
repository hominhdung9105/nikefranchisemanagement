using Inventory.Application.Features.Admin.Commands.CreateStore;
using Inventory.Application.IntegrationEventHandlers;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Interfaces.Services;
using Inventory.Infrastructure.ExternalServices;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using Shared.Common.Security;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Extensions;
using Shared.IntegrationEvents.Events.Franchise;
using System.Security.Cryptography;

namespace Inventory.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddInventoryHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader());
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
        builder.Services.AddHealthChecks();

        builder.Services.AddDbContext<InventoryDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDatabase")));

        builder.Services.AddHttpClient<IProductCatalogClient, ProductCatalogClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["Services:Product"]
                ?? throw new InvalidOperationException("Product service URL not configured"));
            client.AddInternalApiKeyHeader(builder.Configuration);
        });

        builder.Services.AddHttpClient<IProfileDirectoryClient, ProfileDirectoryClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["Services:Profile"]
                ?? throw new InvalidOperationException("Profile service URL not configured"));
            client.AddInternalApiKeyHeader(builder.Configuration);
        });

        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services);
        ConfigureEventBus(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigureInventoryPipelineAsync(this WebApplication app)
    {
        await ApplyMigrationsAndSeedAsync(app);

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options
                    .WithTitle("Inventory API - Nike Franchise Management")
                    .WithTheme(ScalarTheme.Purple)
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
            });
        }

        if (!app.Environment.IsDevelopment())
            app.UseHttpsRedirection();

        app.UseCors("AllowAll");
        app.UseGlobalResponseMiddleware();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthChecks("/health");
        app.UseInventoryEventSubscriptions();

        return app;
    }

    public static WebApplication UseInventoryEventSubscriptions(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("InventoryEventSubscriptions");

        try
        {
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
            eventBus.Subscribe<FranchiseStoreCreationRequestedIntegrationEvent,
                               FranchiseStoreCreationRequestedIntegrationEventHandler>();
            logger.LogInformation("Inventory integration event subscriptions configured.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to configure inventory integration event subscriptions at startup.");
        }

        return app;
    }

    // â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection    = configuration.GetSection("JwtConfig");
        var publicKeyPath = jwtSection["PublicKeyPath"];

        if (string.IsNullOrEmpty(publicKeyPath))
            throw new InvalidOperationException("Jwt:PublicKeyPath is not configured.");

        if (!File.Exists(publicKeyPath))
            throw new InvalidOperationException($"Public key not found at: {publicKeyPath}");

        var publicKeyPem = File.ReadAllText(publicKeyPath);
        var rsa = RSA.Create();
        rsa.ImportFromPem(publicKeyPem);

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
                IssuerSigningKey         = new RsaSecurityKey(rsa)
            };
        });

        services.AddAuthorization();
    }

    private static void ConfigureDependencies(IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IInspectorProfileRepository, InspectorProfileRepository>();
        services.AddScoped<IStoreInventoryRepository, StoreInventoryRepository>();
        services.AddScoped<IInventoryTransactionRepository, InventoryTransactionRepository>();
        services.AddScoped<IStoreStatusHistoryRepository, StoreStatusHistoryRepository>();
        services.AddScoped<IStoreProvisioningService, StoreProvisioningService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Event handlers
        services.AddScoped<FranchiseStoreCreationRequestedIntegrationEventHandler>();
        services.AddScoped<InternalApiKeyFilter>();

        // MediatR â€” scan Application assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(CreateStoreCommand).Assembly));
    }

    private static void ConfigureEventBus(IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
        services.AddEventBus(rabbitMqHost);
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
        await db.Database.MigrateAsync();

        var seeder = new DataSeeder(db);
        await seeder.SeedAsync();
    }
}

