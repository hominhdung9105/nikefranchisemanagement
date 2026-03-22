using Microsoft.EntityFrameworkCore;
using Product.Infrastructure.Persistence;
using Product.Application.Interface.Repositories;
using Product.Infrastructure.Repositories;
using Product.Application.Interface.Services;
using Product.Application.Services;
using Product.Infrastructure.ExternalServices;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// =========================
// Database
// =========================
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ProductDatabase")
    )
);

// =========================
// Repository
// =========================
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// =========================
// Services
// =========================
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductVariantService, ProductVariantService>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();

// ✅ FIX: Register Inventory API Client
builder.Services.AddHttpClient<IInventoryApiClient, InventoryApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:Inventory"]
            ?? throw new InvalidOperationException("Inventory service URL not configured")
    );
});

// =========================
// Controllers + JSON
// =========================
builder.Services.AddControllers()
    .AddJsonOptions(x =>
    {
        x.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

        x.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddControllersWithViews();

// =========================
// OpenAPI
// =========================
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

// =========================
// CORS
// =========================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins("https://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// =========================
// Apply Migration (Docker)
// =========================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    db.Database.Migrate();
}

// =========================
// Development Tools
// =========================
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
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();

// =========================
// Seed Data
// =========================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Starting database seeding...");

        var context = services.GetRequiredService<ProductDbContext>();
        var seeder = new DataSeeder(context);
        await seeder.SeedAsync();

        var categoryCount = await context.Categories.CountAsync();
        var productCount = await context.Products.CountAsync();
        var variantCount = await context.Set<Product.Domain.Entities.ProductVariant>().CountAsync();

        logger.LogInformation("Database seeding completed successfully.");
        logger.LogInformation($"Categories: {categoryCount}, Products: {productCount}, Variants: {variantCount}");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while seeding the database.");
        throw;
    }
}

app.Run();
