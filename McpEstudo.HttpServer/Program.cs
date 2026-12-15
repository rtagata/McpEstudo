using Microsoft.AspNetCore.Authentication;
using McpEstudo.HttpServer.Seguranca;
using McpEstudo.HttpServer.Tools;
using McpEstudo.HttpServer.Dados;
using Microsoft.EntityFrameworkCore;

// ============================================================
// SERVIDOR MCP HTTP COM ASP.NET CORE
// PASSO 1: servidor no ar numa URL, endpoint /mcp.
// PASSO 3 E 4: autenticacao por chave de API com handler
// oficial e autorizacao por politica, SomenteAdmin.
// ============================================================
var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication("ApiKey")
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>("ApiKey", null);

builder.Services.AddAuthorization(opcoes =>
{
    opcoes.AddPolicy("SomenteAdmin", politica => politica.RequireRole("admin"));
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddHealthChecks();
builder.Services.AddDbContext<EstudoDbContext>(opcoes =>
    opcoes.UseSqlite(builder.Configuration.GetConnectionString("Estudo") ?? "Data Source=estudo.db"));

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<FerramentasHttp>();

var app = builder.Build();

using (var escopo = app.Services.CreateScope())
{
    var banco = escopo.ServiceProvider.GetRequiredService<EstudoDbContext>();
    banco.Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapMcp("/mcp").RequireAuthorization();
app.MapHealthChecks("/saude").AllowAnonymous();

app.Run();

// Permite ao teste de integracao subir o servidor em memoria.
public partial class Program { }