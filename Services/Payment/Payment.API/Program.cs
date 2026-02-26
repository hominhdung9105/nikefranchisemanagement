using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Payment.Application.Interface.Repositories;
using Payment.Application.Interfaces.Services;
using Payment.Application.Options;
using Payment.Application.Services;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Repositories;
using Shared.EventBus.Extensions;

var builder = WebApplication.CreateBuilder(args);

//// Override ConnectionString with environment variables
//builder.Configuration["ConnectionStrings:PaymentDatabase"] =
//    $"Server={Environment.GetEnvironmentVariable("PAYMENT_DB_SERVER")};Database={Environment.GetEnvironmentVariable("PAYMENT_DB_NAME")};User Id={Environment.GetEnvironmentVariable("PAYMENT_DB_USER")};Password={Environment.GetEnvironmentVariable("PAYMENT_DB_PASSWORD")};TrustServerCertificate={Environment.GetEnvironmentVariable("PAYMENT_DB_TRUST_CERTIFICATE")};";

builder.Configuration["RabbitMQ:Host"] = Environment.GetEnvironmentVariable("RABBITMQ_HOST")
    ?? builder.Configuration["RabbitMQ:Host"];

var vnpayMapping = new Dictionary<string, string>
{
    ["VnPay:BaseUrl"] = "VNPAY_BASE_URL",
    ["VnPay:TmnCode"] = "VNPAY_TMN_CODE",
    ["VnPay:HashSecret"] = "VNPAY_HASH_SECRET",
    ["VnPay:ReturnUrl"] = "VNPAY_RETURN_URL"
};

foreach (var (configKey, envKey) in vnpayMapping)
    builder.Configuration[configKey] = Environment.GetEnvironmentVariable(envKey) ?? builder.Configuration[configKey];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDatabase")));

builder.Services.Configure<VnPayOptions>(builder.Configuration.GetSection("VnPay"));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IVnPayService, VnPayService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IRefundService, RefundService>();

var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
builder.Services.AddEventBus(rabbitHost);

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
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
