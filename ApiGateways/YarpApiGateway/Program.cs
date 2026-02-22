using System.Security.Cryptography;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

// Load environment variables from .env file
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../env/gateway.env");
if (File.Exists(envPath)) Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Override configuration with environment variables
builder.Configuration["JwtConfig:Issuer"] = Environment.GetEnvironmentVariable("JWT_ISSUER");
builder.Configuration["JwtConfig:Audience"] = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
builder.Configuration["JwtConfig:PublicKeyPath"] = Environment.GetEnvironmentVariable("JWT_PUBLIC_KEY_PATH");

// Override service endpoints
builder.Configuration["ReverseProxy:Clusters:auth-cluster:Destinations:authService:Address"] = 
    Environment.GetEnvironmentVariable("AUTH_SERVICE_URL");
builder.Configuration["ReverseProxy:Clusters:role-cluster:Destinations:roleService:Address"] = 
    Environment.GetEnvironmentVariable("ROLE_SERVICE_URL");
builder.Configuration["ReverseProxy:Clusters:user-cluster:Destinations:userService:Address"] = 
    Environment.GetEnvironmentVariable("USER_SERVICE_URL");
builder.Configuration["ReverseProxy:Clusters:product-cluster:Destinations:productService:Address"] = 
    Environment.GetEnvironmentVariable("PRODUCT_SERVICE_URL");
builder.Configuration["ReverseProxy:Clusters:userProfile-cluster:Destinations:userProfileService:Address"] = 
    Environment.GetEnvironmentVariable("USERPROFILE_SERVICE_URL");

builder.Services.AddOpenApi();

//LOAD PUBLIC KEY
var jwtSection = builder.Configuration.GetSection("JwtConfig");

var rsa = RSA.Create();
rsa.ImportFromPem(
    File.ReadAllText(jwtSection["PublicKeyPath"]!)
);

var rsaKey = new RsaSecurityKey(rsa);

//AUTHENTICATION (RS256)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = rsaKey
        };
    });

builder.Services.AddAuthorizationBuilder();
//.SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
//    .RequireAuthenticatedUser()
//    .Build());

//Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();

app.Run();
