using Profile.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddProfileHosting();

var app = builder.Build();
await app.ConfigureProfilePipelineAsync();
await app.RunAsync();
