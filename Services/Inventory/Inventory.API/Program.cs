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

// ================= CORS =================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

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

// ================= Database =================

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("InventoryDatabase")));

// ================= Repositories =================

builder.Services.AddScoped<IStoreRepository, StoreRepository>();
builder.Services.AddScoped<IStoreInventoryRepository, StoreInventoryRepository>();
builder.Services.AddScoped<IInventoryTransactionRepository, InventoryTransactionRepository>();
builder.Services.AddScoped<IStockReservationRepository, StockReservationRepository>();
builder.Services.AddScoped<IProcessedEventRepository, ProcessedEventRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ================= Services =================

builder.Services.AddScoped<IInventoryService, InventoryService>();

// ================= Event Bus (RabbitMQ) =================

var rabbitMqHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
builder.Services.AddEventBus(rabbitMqHost);

// ================= Event Handlers =================

builder.Services.AddScoped<IIntegrationEventHandler<OrderPlacedIntegrationEvent>, OrderPlacedEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<OrderPaidIntegrationEvent>, OrderPaidEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<OrderCancelledIntegrationEvent>, OrderCancelledEventHandler>();

// ================= Background Jobs =================

builder.Services.AddHostedService<ReservationExpirationJob>();

var app = builder.Build();

// ================= Auto Migration =================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.Migrate();
}

// ================= Subscribe Events =================

using (var scope = app.Services.CreateScope())
{
    var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

    eventBus.Subscribe<OrderPlacedIntegrationEvent, OrderPlacedEventHandler>();
    eventBus.Subscribe<OrderPaidIntegrationEvent, OrderPaidEventHandler>();
    eventBus.Subscribe<OrderCancelledIntegrationEvent, OrderCancelledEventHandler>();
}

// ================= Development Tools =================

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

    // Seed Data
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