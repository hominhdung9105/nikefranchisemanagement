using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Infrastructure.Persistence;
using Product.Infrastructure.Repositories;
using Product.Infrastructure.Services;
using Scalar.AspNetCore;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using Shared.Common.Security;
using System.Text.Json.Serialization;

namespace Product.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddProductHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<ProductDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ProductDatabase")));

        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
        builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
        builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<InternalApiKeyFilter>();

        builder.Services.AddHttpClient<IInventoryApiClient, InventoryApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["Services:Inventory"]
                ?? throw new InvalidOperationException("Inventory service URL not configured"));
            client.AddInternalApiKeyHeader(builder.Configuration);
        });

        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Product.Application.Features.Products.GetAllProductsQuery).Assembly);
        });

        builder.Services.AddControllers()
            .AddJsonOptions(x =>
            {
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                x.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            });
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
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowSpecificOrigins", policy =>
            {
                policy.WithOrigins("https://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return builder;
    }

    public static async Task<WebApplication> ConfigureProductPipelineAsync(this WebApplication app)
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

        app.UseCors("AllowSpecificOrigins");
        app.UseGlobalResponseMiddleware();
        app.UseAuthorization();
        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }

    private static async Task ApplyMigrationsAndSeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<ProductDbContext>();
        await db.Database.MigrateAsync();

        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Starting database seeding...");

        var seeder = new DataSeeder(db);
        await seeder.SeedAsync();

        var categoryCount = await db.Categories.CountAsync();
        var productCount = await db.Products.CountAsync();
        var variantCount = await db.Set<Product.Domain.Entities.ProductVariant>().CountAsync();

        logger.LogInformation("Database seeding completed successfully.");
        logger.LogInformation("Categories: {CategoryCount}, Products: {ProductCount}, Variants: {VariantCount}", categoryCount, productCount, variantCount);
    }
}
