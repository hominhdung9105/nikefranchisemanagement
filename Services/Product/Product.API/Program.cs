using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Product.Infrastructure.Persistence;
using Product.Application.Interface.Repositories;
using Product.Infrastructure.Repositories;
using Product.Application.Interface.Services;
using Product.Application.Services;
using Scalar.AspNetCore;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../env/product.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Override ConnectionString with environment variables
builder.Configuration["ConnectionStrings:ProductDatabase"] =
    $"Server={Environment.GetEnvironmentVariable("PRODUCT_DB_SERVER")};Database={Environment.GetEnvironmentVariable("PRODUCT_DB_NAME")};User Id={Environment.GetEnvironmentVariable("PRODUCT_DB_USER")};Password={Environment.GetEnvironmentVariable("PRODUCT_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("PRODUCT_DB_TRUST_CERTIFICATE")};";


// Add services to the container.
builder.Services.AddDbContext<ProductDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("ProductDatabase")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductVariantService, ProductVariantService>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();

builder.Services.AddControllers()
 .AddJsonOptions(x =>
  {
      x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
      x.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
  });
builder.Services.AddControllersWithViews();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins("https://localhost:5173") // Replace with your front-end URL
              .AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowSpecificOrigins");

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ProductDbContext>();
        // context.Database.Migrate(); // Optional: Ensure database is created/migrated
        var seeder = new ProductDbContextSeed(context);
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
