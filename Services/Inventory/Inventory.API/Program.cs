using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Inventory.Application.Interface.Repositories;
using Inventory.Application.Interface.Services;
using Inventory.Application.Services;
using Inventory.Application.EventHandlers;
using Inventory.Application.BackgroundJobs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Shared.EventBus.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// JWT Authentication with RSA Public Key
var publicKeyPath = builder.Configuration["Jwt:PublicKeyPath"] ?? "D:/OJT/nikefranchisemanagement/Services/IAM/IAM.API/env/iam/public.pem";

if (!File.Exists(publicKeyPath))
{
    Console.WriteLine($"[WARNING] Public key not found at: {publicKeyPath}");
}
else
{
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
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "iam-service",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "api-gateway",
            IssuerSigningKey = new RsaSecurityKey(rsa)
        };
    });

    builder.Services.AddAuthorization();
}

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDatabase")));

// Register Repositories
builder.Services.AddScoped<IStoreRepository, StoreRepository>();
builder.Services.AddScoped<IStoreInventoryRepository, StoreInventoryRepository>();
builder.Services.AddScoped<IInventoryTransactionRepository, InventoryTransactionRepository>();
builder.Services.AddScoped<IStockReservationRepository, StockReservationRepository>();
builder.Services.AddScoped<IProcessedEventRepository, ProcessedEventRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register Services
builder.Services.AddScoped<IInventoryService, InventoryService>();

// Event Bus Configuration (RabbitMQ)
var rabbitMqHost = builder.Configuration.GetConnectionString("RabbitMQ") ?? "localhost";
builder.Services.AddEventBus(rabbitMqHost);

// CORE FLOW 1: Register Event Handlers
builder.Services.AddScoped<IIntegrationEventHandler<OrderPlacedIntegrationEvent>, OrderPlacedEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<OrderPaidIntegrationEvent>, OrderPaidEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<OrderCancelledIntegrationEvent>, OrderCancelledEventHandler>();

// CRITICAL: Background Job for Reservation Expiration
builder.Services.AddHostedService<ReservationExpirationJob>();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.Migrate();
}

// CORE FLOW 1: Subscribe to Integration Events
var eventBus = app.Services.GetRequiredService<IEventBus>();
eventBus.Subscribe<OrderPlacedIntegrationEvent, OrderPlacedEventHandler>();
eventBus.Subscribe<OrderPaidIntegrationEvent, OrderPaidEventHandler>();
eventBus.Subscribe<OrderCancelledIntegrationEvent, OrderCancelledEventHandler>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("Inventory API - Nike Franchise Management")
            .WithTheme(ScalarTheme.Purple)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });

    // Seed Data on Startup
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
        var seeder = new DataSeeder(context);
        await seeder.SeedAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
