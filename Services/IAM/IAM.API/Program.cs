using System.Security.Cryptography;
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
using Shared.EventBus.Extensions;
using IAM.API.Middlewares;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
using Shared.IntegrationEvents.Events.Inventory;
using IAM.Application.IntegrationEventHandlers;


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

// DbContext
builder.Services.AddDbContext<IAMDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IAMDatabase")));

// Options binding
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("JwtConfig"));

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

// JWT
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
builder.Services.AddScoped<IEmailService, EmailService>();

// Event Bus (RabbitMQ)
var rabbitMqHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
builder.Services.AddEventBus(rabbitMqHost);
builder.Services.AddScoped<FranchiseContractSignedIntegrationEventHandler>();
builder.Services.AddScoped<StoreCreatedIntegrationEventHandler>();

// Register Seeder
builder.Services.AddScoped<DataSeeder>();


var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IAMDbContext>();
    db.Database.Migrate();
}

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

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

var eventBus = app.Services.GetRequiredService<IEventBus>();
eventBus.Subscribe<FranchiseContractSignedIntegrationEvent, FranchiseContractSignedIntegrationEventHandler>();
eventBus.Subscribe<StoreCreatedIntegrationEvent, StoreCreatedIntegrationEventHandler>();

app.Run();
