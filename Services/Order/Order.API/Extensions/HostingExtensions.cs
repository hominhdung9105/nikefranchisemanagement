using System.Security.Claims;
using System.Security.Cryptography;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Infrastructure.Persistence;
using Order.Infrastructure.Repositories;
using Order.Infrastructure.Services;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using Shared.Common.Security;
using Shared.EventBus.Extensions;

namespace Order.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddOrderHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
                policy.SetIsOriginAllowed(_ => true)
                    .AllowAnyMethod()
                    .AllowAnyHeader());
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

        builder.Services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDatabase")));

        ConfigureSecurity(builder.Services, builder.Configuration);
        ConfigureDependencies(builder.Services, builder.Configuration);
        ConfigureEventBus(builder.Services, builder.Configuration);

        return builder;
    }

    public static async Task<WebApplication> ConfigureOrderPipelineAsync(this WebApplication app)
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

    private static void ConfigureDependencies(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<InternalApiKeyFilter>();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Order.Application.Features.Orders.Commands.CreateOrderCommand).Assembly);
        });

        services.AddHttpClient<IOrderIntegrationService, OrderIntegrationService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5003");
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();

        services.AddHttpClient<IPaymentIntegrationService, PaymentIntegrationService>(client =>
        {
            client.BaseAddress = new Uri(configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5003");
            client.Timeout = TimeSpan.FromSeconds(30);
            client.AddInternalApiKeyHeader(configuration);
        }).AddStandardResilienceHandler();
    }

    private static void ConfigureEventBus(IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
        services.AddEventBus(rabbitMqHost);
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
                IssuerSigningKey = new RsaSecurityKey(rsa),
                RoleClaimType = ClaimTypes.Role
            };
        });

        services.AddAuthorization();
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
        await db.Database.MigrateAsync();

        var seeder = new DataSeeder(db);
        await seeder.SeedAsync();
    }
}
