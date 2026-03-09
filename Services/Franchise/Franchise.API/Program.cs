using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Franchise.Infrastructure.Persistence;
using Franchise.Application.Interface.Repositories;
using Franchise.Infrastructure.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<FranchiseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FranchiseDatabase")));

// =========================
// Repositories
// =========================
builder.Services.AddScoped<IFranchiseApplicationRepository, FranchiseApplicationRepository>();
builder.Services.AddScoped<IFranchiseeRepository, FranchiseeRepository>();
builder.Services.AddScoped<IFranchisePackageRepository, FranchisePackageRepository>();
builder.Services.AddScoped<IFranchiseContractRepository, FranchiseContractRepository>();
builder.Services.AddScoped<IRoyaltyTransactionRepository, RoyaltyTransactionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// =========================
// Services
// =========================
builder.Services.AddScoped<IAdminFranchiseService, AdminFranchiseService>();
builder.Services.AddScoped<IFranchisePackageService, FranchisePackageService>();

var app = builder.Build();

// Apply pending migrations on startup Docker
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FranchiseDbContext>();
    db.Database.Migrate();

    // Seed test data
    var seeder = new DataSeeder(db);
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
