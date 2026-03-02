using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Order.Infrastructure.Persistence;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Application.Services;
using Order.Application.EventHandlers;
using Order.Infrastructure.Repositories;
using Order.Infrastructure.Services;
using Order.Infrastructure.HttpClients;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using Shared.EventBus.Extensions;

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

// Dependency Injection for Repositories
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartItemRepository, CartItemRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IOrderStatusHistoryRepository, OrderStatusHistoryRepository>();
builder.Services.AddScoped<IReturnRequestRepository, ReturnRequestRepository>();
builder.Services.AddScoped<IReturnRequestItemRepository, ReturnRequestItemRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Dependency Injection for Services
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// HttpClient for Product Service
builder.Services.AddHttpClient<IProductVariantClient, ProductVariantClient>();

// HttpClient for Payment Service (Internal API)
var paymentServiceUrl = builder.Configuration.GetValue<string>("Services:PaymentApi") ?? "http://localhost:5006";
builder.Services.AddHttpClient<IPaymentServiceClient, PaymentServiceClient>(client =>
{
    client.BaseAddress = new Uri(paymentServiceUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Event Bus Configuration (RabbitMQ)
var rabbitMqHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
builder.Services.AddEventBus(rabbitMqHost);

// Event Handlers Registration
builder.Services.AddScoped<IIntegrationEventHandler<StockReservedIntegrationEvent>, StockReservedEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<StockReservationFailedIntegrationEvent>, StockReservationFailedEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<PaymentCompletedIntegrationEvent>, PaymentCompletedEventHandler>();
builder.Services.AddScoped<IIntegrationEventHandler<PaymentFailedIntegrationEvent>, PaymentFailedEventHandler>();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    db.Database.Migrate();
}

// Subscribe to Integration Events
var eventBus = app.Services.GetRequiredService<IEventBus>();
eventBus.Subscribe<StockReservedIntegrationEvent, StockReservedEventHandler>();
eventBus.Subscribe<StockReservationFailedIntegrationEvent, StockReservationFailedEventHandler>();
eventBus.Subscribe<PaymentCompletedIntegrationEvent, PaymentCompletedEventHandler>();
eventBus.Subscribe<PaymentFailedIntegrationEvent, PaymentFailedEventHandler>();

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
