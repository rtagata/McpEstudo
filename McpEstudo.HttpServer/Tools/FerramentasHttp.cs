using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;
using McpEstudo.HttpServer.Dados;
using Microsoft.EntityFrameworkCore;

namespace McpEstudo.HttpServer.Tools;

// ============================================================
// FERRAMENTAS DO SERVIDOR HTTP
// PASSO 4: autorizacao por politica do ASP.NET Core.
// somar e dividir exigem a politica SomenteAdmin, hora
// atual e consulta e aceita qualquer autenticado.
// PASSO 5: registrar_nota grava no SQLite, exige admin.
// listar_notas consulta o banco, aceita qualquer autenticado.
// PASSO 6: log estruturado de chamada, negacao e nota,
// sem registrar conteudo sensivel, so metadados.
// ============================================================
[McpServerToolType]
public sealed class FerramentasHttp
{
    private readonly IHttpContextAccessor _contexto;
    private readonly IAuthorizationService _autorizacao;
    private readonly EstudoDbContext _banco;
    private readonly ILogger<FerramentasHttp> _log;

    public FerramentasHttp(
        IHttpContextAccessor contexto,
        IAuthorizationService autorizacao,
        EstudoDbContext banco,
        ILogger<FerramentasHttp> log)
    {
        _contexto = contexto;
        _autorizacao = autorizacao;
        _banco = banco;
        _log = log;
    }
    
    private void RegistrarChamada(string ferramenta)
    {
        string papel = _contexto.HttpContext?.User.Identity?.Name ?? "desconhecido";
        _log.LogInformation("Ferramenta {Ferramenta} chamada pelo papel {Papel}", ferramenta, papel);
    }

    private async Task ExigirAdminAsync()
    {
        var usuario = _contexto.HttpContext?.User;
        var resultado = usuario is null
            ? AuthorizationResult.Failed()
            : await _autorizacao.AuthorizeAsync(usuario, "SomenteAdmin");

        if (!resultado.Succeeded)
        {
            string papel = usuario?.Identity?.Name ?? "desconhecido";
            _log.LogWarning("Acesso negado a ferramenta de admin para o papel {Papel}", papel);
            throw new UnauthorizedAccessException("Acesso negado: esta ferramenta exige papel admin.");
        }
    }

    [McpServerTool(Name = "somar")]
    [Description("Soma dois numeros inteiros entre -1000 e 1000.")]
    public async Task<int> Somar(int a, int b)
    {
        RegistrarChamada("somar");
        await ExigirAdminAsync();

        if (a is < -1000 or > 1000 || b is < -1000 or > 1000)
            throw new ArgumentException("Valores devem estar entre -1000 e 1000.");

        return a + b;
    }

    [McpServerTool(Name = "dividir")]
    [Description("Divide dois numeros, barrando divisao por zero.")]
    public async Task<double> Dividir(double a, double b)
    {
        RegistrarChamada("dividir");
        await ExigirAdminAsync();

        if (b == 0)
            throw new ArgumentException("Divisao por zero nao e permitida.");

        return a / b;
    }

    [McpServerTool(Name = "obter_hora_atual")]
    [Description("Obtem a data e hora atual do servidor.")]
    public string ObterHoraAtual()
    {
        RegistrarChamada("obter_hora_atual");
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }
    
    [McpServerTool(Name = "registrar_nota")]
    [Description("Registra uma nota no banco de dados. Exige papel admin.")]
    public async Task<string> RegistrarNota(string texto)
    {
        RegistrarChamada("registrar_nota");
        await ExigirAdminAsync();

        var nota = new Nota { Texto = texto, CriadaEm = DateTime.Now };
        _banco.Notas.Add(nota);
        await _banco.SaveChangesAsync();
        
        _log.LogInformation("Nota registrada com id {NotaId}", nota.Id);

        return $"Nota {nota.Id} registrada: {nota.Texto}";
    }

    [McpServerTool(Name = "listar_notas")]
    [Description("Lista as notas registradas no banco de dados.")]
    public async Task<string> ListarNotas()
    {
        RegistrarChamada("listar_nota");
        
        var notas = await _banco.Notas
            .OrderBy(n => n.Id)
            .ToListAsync();

        if (notas.Count == 0)
            return "Nenhuma nota registrada.";

        return string.Join("\n", notas.Select(n =>
            $"{n.Id} - {n.CriadaEm:dd/MM/yyyy HH:mm:ss} - {n.Texto}"));
    }
    
    [McpServerTool(Name = "operacao_lenta")]
    [Description("Simula uma operacao demorada, esperando os segundos pedidos. Respeita cancelamento.")]
    public async Task<string> OperacaoLenta(int segundos, CancellationToken cancelamento)
    {
        RegistrarChamada("operacao_lenta");

        if (segundos is < 0 or > 30)
            throw new ArgumentException("Segundos devem estar entre 0 e 30.");

        try
        {
            await Task.Delay(TimeSpan.FromSeconds(segundos), cancelamento);
        }
        catch (OperationCanceledException)
        {
            _log.LogWarning("Operacao lenta cancelada pelo cliente apos desistir de esperar");
            throw;
        }

        return $"Operacao concluida apos {segundos} segundos.";
    }
}