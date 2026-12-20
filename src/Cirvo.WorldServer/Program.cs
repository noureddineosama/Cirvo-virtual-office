using Cirvo.WorldServer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddWorldServer(builder.Configuration);

var app = builder.Build();
app.UseWorldServer();
app.Run();
