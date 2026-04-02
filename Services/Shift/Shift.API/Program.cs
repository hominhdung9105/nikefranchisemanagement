using Shift.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddShiftHosting();

var app = builder.Build();

await app.ConfigureShiftPipelineAsync();

app.Run();
