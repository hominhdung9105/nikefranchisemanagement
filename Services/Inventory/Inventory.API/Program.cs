using Inventory.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddInventoryHosting();

var app = builder.Build();
await app.ConfigureInventoryPipelineAsync();
app.Run();