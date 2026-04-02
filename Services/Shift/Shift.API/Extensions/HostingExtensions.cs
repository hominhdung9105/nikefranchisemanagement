using System.Security.Cryptography;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Shift.Application.Common.Interfaces;
using Shift.Infrastructure.Persistence;
using Shift.Infrastructure.Repositories;
using Shift.Infrastructure.Services;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Shift.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddShiftHosting(this WebApplicationBuilder builder)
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
        builder.Services.AddHealthChecks();

        var connectionString = builder.Configuration.GetConnectionString("ShiftDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:ShiftDatabase is not configured.");

        builder.Services.AddDbContext<ShiftDbContext>(options =>
            options.UseSqlServer(connectionString));

        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigureShiftPipelineAsync(this WebApplication app)
    {
        await EnsureDatabaseAsync(app);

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

        return app;
    }

    private static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Shift.Application.Features.Shifts.CreateShiftCommand).Assembly);
        });

        services.AddHttpClient<IStaffDirectoryService, StaffDirectoryService>(client =>
        {
            var apiGatewayUrl = configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5003";
            client.BaseAddress = new Uri(apiGatewayUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();
    }

    private static void ConfigureSecurity(IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtConfig");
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

    private static async Task EnsureDatabaseAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShiftDbContext>();
        if (db.Database.GetMigrations().Any())
        {
            await db.Database.MigrateAsync();
            return;
        }

        await db.Database.EnsureCreatedAsync();
    }
}
