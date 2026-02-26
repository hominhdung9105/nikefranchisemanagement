using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UserProfile.Application.Interfaces;
using UserProfile.Application.Services;
using UserProfile.Infrastructure.Repositories;
using UserProfile.Infrastructure.Persistence;
using Shared.EventBus.Extensions;
using Shared.EventBus.Events;
using UserProfile.Application.EventHandlers;

var builder = WebApplication.CreateBuilder(args);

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

// Event Bus (RabbitMQ)
var rabbitMqHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
builder.Services.AddEventBus(rabbitMqHost);

// Register Event Handlers
builder.Services.AddScoped<UserRegisteredEventHandler>();

// Register Seeder
builder.Services.AddScoped<UserProfileDbContextSeed>();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UserProfileDbContext>();
    db.Database.Migrate();
}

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

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Subscribe to Integration Events
using (var scope = app.Services.CreateScope())
{
    var eventBus = scope.ServiceProvider.GetRequiredService<Shared.EventBus.Abstractions.IEventBus>();
    eventBus.Subscribe<UserRegisteredIntegrationEvent, UserRegisteredEventHandler>();
}

app.Run();
