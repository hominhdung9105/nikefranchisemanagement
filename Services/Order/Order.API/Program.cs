using Order.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddOrderHosting();

var app = builder.Build();
await app.ConfigureOrderPipelineAsync();
await app.RunAsync();

