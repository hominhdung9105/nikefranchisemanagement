using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Reporting.Infrastructure.Persistence;

using Reporting.Application.Interface.Services;
using Reporting.Application.Services;
using Reporting.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IManagerDashboardService, ManagerDashboardService>();
builder.Services.AddScoped<IFranchiseeDashboardService, FranchiseeDashboardService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();

// Configure Gateway HTTP Client (BFF)
builder.Services.AddHttpClient<IReportingIntegrationService, ReportingIntegrationService>(client =>
{
    // Points to the Gateway which routes /api/orders, /api/inventory, /api/purchase-orders
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:ApiGateway"] ?? "http://localhost:5000");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddStandardResilienceHandler();

builder.Services.AddDbContext<ReportingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ReportingDatabase")));

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
    db.Database.Migrate();

    // Seed test data
    var seeder = new Reporting.Infrastructure.Persistence.DataSeeder(db);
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
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
