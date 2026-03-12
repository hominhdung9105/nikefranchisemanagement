using Franchise.API.Options;
using Franchise.API.Services;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Application.Services;
using Franchise.Infrastructure.Persistence;
using Franchise.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

//CORS configuration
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
builder.Services.AddOpenApi();

builder.Services.AddDbContext<FranchiseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FranchiseDatabase")));

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.Configure<CloudinarySettings>(options =>
{
    builder.Configuration.GetSection("Cloudinary").Bind(options);

    // Fallback from env vars if any value is missing in appsettings
    options.CloudName = !string.IsNullOrWhiteSpace(options.CloudName)
        ? options.CloudName
        : Environment.GetEnvironmentVariable("Cloudinary__CloudName")
            ?? Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME")
            ?? string.Empty;

    options.ApiKey = !string.IsNullOrWhiteSpace(options.ApiKey)
        ? options.ApiKey
        : Environment.GetEnvironmentVariable("Cloudinary__ApiKey")
            ?? Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY")
            ?? string.Empty;

    options.ApiSecret = !string.IsNullOrWhiteSpace(options.ApiSecret)
        ? options.ApiSecret
        : Environment.GetEnvironmentVariable("Cloudinary__ApiSecret")
            ?? Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET")
            ?? string.Empty;

    if (string.IsNullOrWhiteSpace(options.Folder))
    {
        options.Folder = "nike-franchise";
    }

    if (options.MaxFileSizeBytes <= 0)
    {
        options.MaxFileSizeBytes = 10 * 1024 * 1024;
    }
});
// ================= JWT Authentication =================

var jwtSection = builder.Configuration.GetSection("JwtConfig");

var publicKeyPath = jwtSection["PublicKeyPath"];

if (string.IsNullOrEmpty(publicKeyPath))
{
    throw new Exception("Jwt:PublicKeyPath is not configured.");
}

if (!File.Exists(publicKeyPath))
{
    throw new Exception($"Public key not found at: {publicKeyPath}");
}

var publicKeyPem = File.ReadAllText(publicKeyPath);
var rsa = RSA.Create();
rsa.ImportFromPem(publicKeyPem);

builder.Services.AddAuthentication(options =>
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

builder.Services.AddAuthorization();


// =========================
// Repositories
// =========================
builder.Services.AddScoped<IFranchiseApplicationRepository, FranchiseApplicationRepository>();
builder.Services.AddScoped<IFranchiseeRepository, FranchiseeRepository>();
builder.Services.AddScoped<IFranchisePackageRepository, FranchisePackageRepository>();
builder.Services.AddScoped<IFranchiseContractRepository, FranchiseContractRepository>();
builder.Services.AddScoped<IRoyaltyTransactionRepository, RoyaltyTransactionRepository>();
builder.Services.AddScoped<ISiteInspectionRepository, SiteInspectionRepository>();
builder.Services.AddScoped<IPackageSelectionRepository, PackageSelectRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// =========================
// Services
// =========================
builder.Services.AddScoped<IAdminFranchiseService, AdminFranchiseService>();
builder.Services.AddScoped<IPublicFranchiseService, PublicFranchiseService>();
builder.Services.AddScoped<IConsultantFranchiseService, ConsultantFranchiseService>();
builder.Services.AddScoped<IFranchiseeService, FranchiseeService>();
builder.Services.AddScoped<IOrderRoyaltyIntegrationService, OrderRoyaltyIntegrationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IImageStorageService, CloudinaryImageStorageService>();
builder.Services.AddScoped<IFranchisePackageService, FranchisePackageService>();
builder.Services.AddScoped<IPdfGeneratorService, Franchise.Infrastructure.Services.PdfGeneratorService>();

// =========================
// Integration Service with HttpClient
// =========================
builder.Services.AddHttpClient<IFranchiseIntegrationService, Franchise.Infrastructure.Services.FranchiseIntegrationService>(client =>
{
    var apiGatewayUrl = builder.Configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5000";
    client.BaseAddress = new Uri(apiGatewayUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddStandardResilienceHandler();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FranchiseDbContext>();
    db.Database.Migrate();

    // Seed test data
    var seeder = new DataSeeder(db);
    await seeder.SeedAsync();
}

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
// app.UseAuthentication();
// app.UseAuthorization();
app.MapControllers();

app.Run();
