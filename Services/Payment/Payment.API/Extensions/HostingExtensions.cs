using MediatR;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Payment.Application.Interface.Repositories;
using Payment.API.Services;
using Payment.Application.Interface.Services;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Repositories;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using Shared.Common.Security;

namespace Payment.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddPaymentHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });

        builder.Services.AddControllers();
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var error = ResponseError.ValidationFailed.GetAttr();
                return new BadRequestObjectResult(new ApiResponse<object>
                {
                    Succeeded = false,
                    Code = error.Code,
                    Message = error.Message,
                    Data = context.ModelState
                });
            };
        });
        builder.Services.AddOpenApi();
        builder.Services.AddHealthChecks();

        builder.Services.AddDbContext<PaymentDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDatabase")));

        ConfigureSecurity(builder.Services, builder.Configuration);
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<InternalApiKeyFilter>();
        builder.Services.AddSingleton<PaymentOutboxDispatchService>();
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Payment.Application.Features.Payments.Queries.GetPaymentByIdQuery).Assembly);
        });

        var gateway = builder.Configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5003";
        builder.Services.AddHttpClient<IOrderCompletionClient, OrderCompletionClient>(client =>
        {
            client.BaseAddress = new Uri(gateway.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(120);
            client.AddInternalApiKeyHeader(builder.Configuration);
        }).AddStandardResilienceHandler();

        builder.Services.AddHttpClient<IPurchaseOrderCompletionClient, PurchaseOrderCompletionClient>(client =>
        {
            client.BaseAddress = new Uri(gateway.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(120);
            client.AddInternalApiKeyHeader(builder.Configuration);
        }).AddStandardResilienceHandler();

        builder.Services.AddHostedService<PaymentOutboxDispatcherHostedService>();

        return builder;
    }

    public static async Task<WebApplication> ConfigurePaymentPipelineAsync(this WebApplication app)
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
        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
        await db.Database.MigrateAsync();

        var seeder = new DataSeeder(db);
        await seeder.SeedAsync();
    }

    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtConfig");
        var publicKeyPath = jwtSection["PublicKeyPath"];

        if (string.IsNullOrWhiteSpace(publicKeyPath))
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
                IssuerSigningKey = new RsaSecurityKey(rsa),
                RoleClaimType = System.Security.Claims.ClaimTypes.Role
            };
        });

        services.AddAuthorization();
    }
}
