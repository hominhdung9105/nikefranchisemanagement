using IAM.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddIAMHosting();

var app = builder.Build();

await app.ConfigureIAMPipelineAsync();

app.Run();
