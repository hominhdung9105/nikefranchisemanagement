using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Order.Infrastructure.Persistence;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Application.Interface.Repositories;
using Order.Infrastructure.Repositories;
using Order.Application.Interface.Services;
using Order.Application.Services;
using Order.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .SetIsOriginAllowed(_ => true)
            .AllowAnyMethod()
            .AllowAnyHeader()
    );
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDatabase")));

// Repositories
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IOrderService, OrderService>(); // Moved from 'Services' section

// Configure Gateway HTTP Client (BFF proxy for Product, Inventory, Franchise)
builder.Services.AddHttpClient<IOrderIntegrationService, OrderIntegrationService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5000");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddStandardResilienceHandler();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    db.Database.Migrate();

    // Seed test data
    var seeder = new Order.Infrastructure.Persistence.DataSeeder(db);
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
app.UseAuthorization();

app.MapControllers();

app.Run();
