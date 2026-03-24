using Product.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddProductHosting();

var app = builder.Build();
await app.ConfigureProductPipelineAsync();
await app.RunAsync();
