using Cirvo.Api;
using Cirvo.Api.Extensions;
using Cirvo.Application;
using Cirvo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseStructuredLogging();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApi(builder.Configuration, builder.Environment);

var app = builder.Build();
app.UseApiPipeline();
app.Run();

public partial class Program;
