// ============================================================
// PASSO 9 - TESTES DE INTEGRACAO
// Sobe o servidor inteiro em memoria, com banco temporario,
// do jeito que ele roda em producao: auth, politica e MCP.
// ============================================================
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace McpEstudo.HttpServer.Tests;

public class ServidorFactory : WebApplicationFactory<Program>
{
    private readonly string _bancoTemporario =
        Path.Combine(Path.GetTempPath(), $"estudo-teste-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Estudo", $"Data Source={_bancoTemporario}");
        builder.UseSetting("MCP_API_KEY", "estudo-segredo-123");
    }
}