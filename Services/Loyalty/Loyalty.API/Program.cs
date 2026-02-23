using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Loyalty.Infrastructure.Persistence;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../env/loyalty.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Override ConnectionString with environment variables
builder.Configuration["ConnectionStrings:LoyaltyDatabase"] =
    $"Server={Environment.GetEnvironmentVariable("LOYALTY_DB_SERVER")};Database={Environment.GetEnvironmentVariable("LOYALTY_DB_NAME")};User Id={Environment.GetEnvironmentVariable("LOYALTY_DB_USER")};Password={Environment.GetEnvironmentVariable("LOYALTY_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("LOYALTY_DB_TRUST_CERTIFICATE")};";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<LoyaltyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LoyaltyDatabase")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Seed Data on Startup
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<LoyaltyDbContext>();
        var seeder = new LoyaltyDbContextSeed(context);
        await seeder.SeedAsync();
    }
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
