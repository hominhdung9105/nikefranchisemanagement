using PurchaseOrder.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddPurchaseOrderHosting();

var app = builder.Build();

await app.ConfigurePurchaseOrderPipelineAsync();

app.Run();
