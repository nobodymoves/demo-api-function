using Demo.Api.Sdk;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddHttpClient<DemoApiClient>(client =>
{
    var baseUrl = Environment.GetEnvironmentVariable("APIM_BASE_URL")
        ?? throw new InvalidOperationException("APIM_BASE_URL is not configured.");

    client.BaseAddress = new Uri(baseUrl);
});

builder.Build().Run();