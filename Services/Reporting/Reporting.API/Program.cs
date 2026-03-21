using Reporting.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddReportingHosting();

var app = builder.Build();

await app.ConfigureReportingPipelineAsync();

app.Run();
