using Mail.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddMailHosting();

var app = builder.Build();
app.ConfigureMailPipeline();

app.Run();
