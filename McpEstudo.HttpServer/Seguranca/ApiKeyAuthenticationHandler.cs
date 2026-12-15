using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace McpEstudo.HttpServer.Seguranca;

// ============================================================
// PASSO 3 E 4 - AUTENTICACAO PROFISSIONAL
// AuthenticationHandler oficial do ASP.NET Core: valida a
// chave Bearer e monta a identidade com claim de papel,
// leitura ou admin. Chave invalida vira 401 pelo framework.
// ============================================================
public sealed class ApiKeyAuthenticationHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly Dictionary<string, string> _papeisPorChave;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> opcoes,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IConfiguration configuracao)
        : base(opcoes, logger, encoder)
    {
        _papeisPorChave = new Dictionary<string, string>
        {
            [configuracao["MCP_API_KEY"] ?? "estudo-segredo-123"] = "admin",
            ["chave-leitura-123"] = "leitura"
        };
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? cabecalho = Request.Headers.Authorization;
        string chave = cabecalho?.Replace("Bearer ", "") ?? "";

        if (!_papeisPorChave.TryGetValue(chave, out string? papel))
            return Task.FromResult(AuthenticateResult.Fail("Chave de API ausente ou invalida."));

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, papel),
            new Claim(ClaimTypes.Role, papel)
        };

        var identidade = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identidade);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}