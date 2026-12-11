using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using McpEstudo.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<HoraService>();
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithPromptsFromAssembly();


await builder.Build().RunAsync();