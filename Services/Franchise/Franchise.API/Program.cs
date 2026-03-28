using Franchise.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddFranchiseHosting();

var app = builder.Build();

await app.ConfigureFranchisePipelineAsync();

app.Run();
