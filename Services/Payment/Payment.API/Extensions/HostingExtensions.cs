using MediatR;
using Microsoft.EntityFrameworkCore;
using Payment.Application.Interface.Repositories;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Repositories;
using Scalar.AspNetCore;
using Shared.Common.Extensions;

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
        builder.Services.AddOpenApi();
        builder.Services.AddHealthChecks();

        builder.Services.AddDbContext<PaymentDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDatabase")));

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Payment.Application.Features.Payments.Queries.GetPaymentByIdQuery).Assembly);
        });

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
}
