using System.Security.Cryptography;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PurchaseOrder.Application.Common.Interfaces.Repositories;
using PurchaseOrder.Application.Common.Interfaces.Services;
using PurchaseOrder.Infrastructure.Persistence;
using PurchaseOrder.Infrastructure.Repositories;
using PurchaseOrder.Infrastructure.Services;
using Scalar.AspNetCore;
using Shared.Common.Extensions;
using Shared.Common.Security;

namespace PurchaseOrder.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddPurchaseOrderHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
        });

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddHealthChecks();

        builder.Services.AddDbContext<PurchaseOrderDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("PurchaseOrderDatabase")));

        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigurePurchaseOrderPipelineAsync(this WebApplication app)
    {
        await ApplyMigrationsAsync(app);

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

        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }

    private static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<InternalApiKeyFilter>();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(PurchaseOrder.Application.Features.Admin.Queries.GetPurchaseOrdersQuery).Assembly);
        });

        services.AddHttpClient<IInventoryIntegrationService, InventoryIntegrationService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:InventoryService"] ?? "http://localhost:5005");
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();

        services.AddHttpClient<IProductCatalogService, ProductCatalogService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:ProductService"] ?? "http://localhost:5002");
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();

        services.AddHttpClient<IPaymentIntegrationService, PaymentIntegrationService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:PaymentService"] ?? "http://localhost:5006");
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();
    }

    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtConfig");
        var publicKeyPath = jwtSection["PublicKeyPath"];

        if (string.IsNullOrEmpty(publicKeyPath))
        {
            throw new Exception("Jwt:PublicKeyPath is not configured.");
        }

        if (!File.Exists(publicKeyPath))
        {
            throw new Exception($"Public key not found at: {publicKeyPath}");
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

    private static async Task ApplyMigrationsAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PurchaseOrderDbContext>();
        await db.Database.MigrateAsync();
    }
}
