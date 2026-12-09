using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public sealed class FerramentasEstudo
{
    [McpServerTool, Description("Soma dois números inteiros. Use quando o usuário pedir para somar.")]
    public static int Somar(
        [Description("Primeiro número")] int a,
        [Description("Segundo número")] int b)
    {
        return a + b;
    }

    [McpServerTool, Description("Devolve a data e a hora atual do computador onde o servidor está rodando.")]
    public static string ObterHoraAtual()
    {
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }
}
