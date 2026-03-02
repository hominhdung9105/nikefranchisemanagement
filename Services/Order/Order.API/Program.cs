using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Order.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDatabase")));

// Dependency Injection for Repositories
builder.Services.AddScoped<Order.Application.Interface.Repositories.ICartRepository, Order.Infrastructure.Repositories.CartRepository>();
builder.Services.AddScoped<Order.Application.Interface.Repositories.ICartItemRepository, Order.Infrastructure.Repositories.CartItemRepository>();

// Dependency Injection for Services
builder.Services.AddScoped<Order.Application.Interface.Services.ICartService, Order.Application.Services.CartService>();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    db.Database.Migrate();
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
