using System.Security.Cryptography;
using DotNetEnv;
using IAM.Application.AutoMapper;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Security;
using IAM.Application.Interfaces.Services;
using IAM.Application.Services;
using IAM.Application.Options;
using IAM.Infrastructure.Options;
using IAM.Infrastructure.Persistence;
using IAM.Infrastructure.Repositories;
using IAM.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../env/iam.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Build connection string from environment variables
builder.Configuration["ConnectionStrings:IAMDatabase"] = 
    $"Server={Environment.GetEnvironmentVariable("IAM_DB_SERVER")};Database={Environment.GetEnvironmentVariable("IAM_DB_NAME")};User Id={Environment.GetEnvironmentVariable("IAM_DB_USER")};Password={Environment.GetEnvironmentVariable("IAM_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("IAM_DB_TRUST_CERTIFICATE")};";

// Map environment variables to configuration
var envMapping = new Dictionary<string, string>
{
    ["JwtConfig:Issuer"] = "JWT_ISSUER",
    ["JwtConfig:Audience"] = "JWT_AUDIENCE",
    ["JwtConfig:ExpireMinutes"] = "JWT_EXPIRE_MINUTES",
    ["JwtConfig:KeyId"] = "JWT_KEY_ID",
    ["JwtConfig:PrivateKeyPath"] = "JWT_PRIVATE_KEY_PATH",
    ["JwtConfig:PublicKeyPath"] = "JWT_PUBLIC_KEY_PATH",
    ["EmailSettings:SmtpHost"] = "EMAIL_SMTP_HOST",
    ["EmailSettings:SmtpPort"] = "EMAIL_SMTP_PORT",
    ["EmailSettings:SmtpUser"] = "EMAIL_SMTP_USER",
    ["EmailSettings:SmtpPassword"] = "EMAIL_SMTP_PASSWORD",
    ["EmailSettings:FromEmail"] = "EMAIL_FROM_ADDRESS",
    ["EmailSettings:FromName"] = "EMAIL_FROM_NAME",
    ["EmailSettings:UseSsl"] = "EMAIL_USE_SSL"
};

foreach (var (configKey, envKey) in envMapping)
    builder.Configuration[configKey] = Environment.GetEnvironmentVariable(envKey);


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

// DbContext
builder.Services.AddDbContext<IAMDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IAMDatabase")));

// AutoMapper
builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile).Assembly);

// Options
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("JwtConfig")
);
// Configure EmailOptions
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings")
);

// JWT Authentication (public key verify tokens signed by this service)
var jwtSection = builder.Configuration.GetSection("JwtConfig");
var rsa = RSA.Create();
rsa.ImportFromPem(File.ReadAllText(jwtSection["PublicKeyPath"]!));
var rsaKey = new RsaSecurityKey(rsa);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = rsaKey
        };
    });

builder.Services.AddAuthorization();
// Configure JwtOptions
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("JwtConfig")
);

// Dependency Injection for Application Services
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Register Seeder
builder.Services.AddScoped<DataSeeder>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // Seed Data on Startup
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
    }
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Handle cleanup when app stops
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStopping.Register(() =>
{
    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        seeder.CleanupAsync().GetAwaiter().GetResult();
    }
});

app.Run();
