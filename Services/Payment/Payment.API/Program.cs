using Payment.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddPaymentHosting();

var app = builder.Build();
await app.ConfigurePaymentPipelineAsync();
await app.RunAsync();
