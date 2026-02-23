using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Order.Infrastructure.Persistence;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../env/order.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Override ConnectionString with environment variables
builder.Configuration["ConnectionStrings:OrderDatabase"] =
    $"Server={Environment.GetEnvironmentVariable("ORDER_DB_SERVER")};Database={Environment.GetEnvironmentVariable("ORDER_DB_NAME")};User Id={Environment.GetEnvironmentVariable("ORDER_DB_USER")};Password={Environment.GetEnvironmentVariable("ORDER_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("ORDER_DB_TRUST_CERTIFICATE")};";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDatabase")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
