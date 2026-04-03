using System.Security.Cryptography;
using IAM.Application.Common.Interfaces.Repositories;
using IAM.Application.Common.Interfaces.Security;
using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Auth.Commands.Login;
using IAM.Application.IntegrationEventHandlers;
using IAM.Infrastructure.Persistence;
using IAM.Infrastructure.Repositories;
using IAM.Infrastructure.Security;
using IAM.Infrastructure.Settings;
using IAM.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Extensions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.IAM;
using Shared.IntegrationEvents.Events.Inventory;
using Shared.Common.Security;

namespace IAM.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddIAMHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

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

        builder.Services.AddDbContext<IAMDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("IAMDatabase")));

        ConfigureOptions(builder.Services, builder.Configuration);
        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services, builder.Configuration);
        ConfigureEventBus(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigureIAMPipelineAsync(this WebApplication app)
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
        app.UseIAMEventSubscriptions();

        return app;
    }

    public static WebApplication UseIAMEventSubscriptions(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("IAMEventSubscriptions");

        try
        {
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
            eventBus.Subscribe<FranchiseContractSignedIntegrationEvent, FranchiseContractSignedIntegrationEventHandler>();
            eventBus.Subscribe<StoreCreatedIntegrationEvent, StoreCreatedIntegrationEventHandler>();
            eventBus.Subscribe<StaffAccountCreationRequestedIntegrationEvent, StaffAccountCreationRequestedIntegrationEventHandler>();
            logger.LogInformation("IAM integration event subscriptions configured.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to configure IAM integration event subscriptions at startup.");
        }

        return app;
    }

    private static void ConfigureOptions(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("JwtConfig"));
    }

    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtConfig");
        var publicKeyPath = jwtSection["PublicKeyPath"];

        if (string.IsNullOrEmpty(publicKeyPath))
            throw new InvalidOperationException("JwtConfig:PublicKeyPath is not configured.");

        if (!File.Exists(publicKeyPath))
            throw new InvalidOperationException($"Public key not found at: {publicKeyPath}");

        var rsa = RSA.Create();
        rsa.ImportFromPem(File.ReadAllText(publicKeyPath));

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

    private static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<IProfileServiceClient, ProfileServiceClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["Services:Profile"]
                ?? throw new InvalidOperationException("Profile service URL not configured"));
            client.AddInternalApiKeyHeader(configuration);
        });

        services.AddScoped<IIamEmailService, IamEmailService>();
        services.AddScoped<IEmailOtpService, EmailOtpService>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<FranchiseContractSignedIntegrationEventHandler>();
        services.AddScoped<StoreCreatedIntegrationEventHandler>();
        services.AddScoped<StaffAccountCreationRequestedIntegrationEventHandler>();
        services.AddScoped<DataSeeder>();
        services.AddScoped<InternalApiKeyFilter>();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(LoginCommand).Assembly));
    }

    private static void ConfigureEventBus(IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
        services.AddEventBus(rabbitMqHost);
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAMDbContext>();
        await db.Database.MigrateAsync();

        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
    }
}
