using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UserProfile.Application.Interfaces;
using UserProfile.Application.Services;
using UserProfile.Infrastructure.Repositories;
using UserProfile.Infrastructure.Persistence;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../env/userprofile.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Override ConnectionString with environment variables
builder.Configuration["ConnectionStrings:UserProfileDatabase"] = 
    $"Server={Environment.GetEnvironmentVariable("USERPROFILE_DB_SERVER")};Database={Environment.GetEnvironmentVariable("USERPROFILE_DB_NAME")};User Id={Environment.GetEnvironmentVariable("USERPROFILE_DB_USER")};Password={Environment.GetEnvironmentVariable("USERPROFILE_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("USERPROFILE_DB_TRUST_CERTIFICATE")};";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<UserProfileDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserProfileDatabase")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<IAddressService, AddressService>();

// Register Seeder
builder.Services.AddScoped<UserProfileDbContextSeed>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Seed Data on Startup
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<UserProfileDbContext>();
        var seeder = new UserProfileDbContextSeed(context);
        await seeder.SeedAsync();
    }
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
