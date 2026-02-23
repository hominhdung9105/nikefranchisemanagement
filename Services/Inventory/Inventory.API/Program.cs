using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Inventory.Infrastructure.Persistence;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../env/inventory.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Override ConnectionString with environment variables
builder.Configuration["ConnectionStrings:InventoryDatabase"] =
    $"Server={Environment.GetEnvironmentVariable("INVENTORY_DB_SERVER")};Database={Environment.GetEnvironmentVariable("INVENTORY_DB_NAME")};User Id={Environment.GetEnvironmentVariable("INVENTORY_DB_USER")};Password={Environment.GetEnvironmentVariable("INVENTORY_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("INVENTORY_DB_TRUST_CERTIFICATE")};";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDatabase")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Seed Data on Startup
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
        var seeder = new InventoryDbContextSeed(context);
        await seeder.SeedAsync();
    }
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
