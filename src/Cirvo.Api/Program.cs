using Cirvo.Api;
using Cirvo.Application;
using Cirvo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseApiLogging();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration, builder.Environment);

var app = builder.Build();
app.UseApi();
app.Run();

public partial class Program;
