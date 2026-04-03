using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Profile.Application.Common.Interfaces.Repositories;
using Profile.Application.Features.Profile;
using Profile.Infrastructure.Persistence;
using Profile.Infrastructure.Repositories;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using Shared.Common.Security;

namespace Profile.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddProfileHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
            options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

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

        builder.Services.AddDbContext<ProfileDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ProfileDatabase")));

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<DataSeeder>();
        builder.Services.AddScoped<InternalApiKeyFilter>();

        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateStaffProfileCommand).Assembly));

        return builder;
    }

    public static async Task<WebApplication> ConfigureProfilePipelineAsync(this WebApplication app)
    {
        await ApplyMigrationsAndSeedAsync(app);

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseCors("AllowAll");
        app.UseGlobalResponseMiddleware();
        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProfileDbContext>();
        await db.Database.MigrateAsync();

        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
    }
}

