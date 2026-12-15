// ============================================================
// PASSO 9 - TESTES DE INTEGRACAO
// Cliente MCP de verdade contra o servidor em memoria:
// saude, 401 sem chave, admin somando e gravando,
// leitura barrada na escrita.
// ============================================================
using System.Net;
using System.Text;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace McpEstudo.HttpServer.Tests;

public class TestesIntegracao : IClassFixture<ServidorFactory>
{
    private readonly ServidorFactory _factory;

    public TestesIntegracao(ServidorFactory factory) => _factory = factory;

    private async Task<McpClient> ConectarAsync(string chave)
    {
        var transporte = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri("http://localhost/mcp"),
                TransportMode = HttpTransportMode.StreamableHttp,
                AdditionalHeaders = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {chave}"
                }
            },
            _factory.CreateClient());

        return await McpClient.CreateAsync(transporte);
    }

    private static string Texto(CallToolResult resultado) =>
        ((TextContentBlock)resultado.Content[0]).Text;

    [Fact]
    public async Task Saude_RespondeHealthySemChave()
    {
        var http = _factory.CreateClient();

        var resposta = await http.GetAsync("/saude");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("Healthy", await resposta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Mcp_SemChave_Retorna401()
    {
        var http = _factory.CreateClient();

        var pedido = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };
        pedido.Headers.Accept.ParseAdd("application/json");
        pedido.Headers.Accept.ParseAdd("text/event-stream");

        var resposta = await http.SendAsync(pedido);

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task Admin_ListaFerramentasESoma()
    {
        await using var cliente = await ConectarAsync("estudo-segredo-123");

        var ferramentas = await cliente.ListToolsAsync();
        Assert.Contains(ferramentas, f => f.Name == "somar");
        Assert.Contains(ferramentas, f => f.Name == "registrar_nota");

        var soma = await cliente.CallToolAsync(
            "somar",
            new Dictionary<string, object?> { ["a"] = 10, ["b"] = 20 });

        Assert.Equal("30", Texto(soma));
    }

    [Fact]
    public async Task Leitura_NaoConsegueRegistrarNota()
    {
        await using var cliente = await ConectarAsync("chave-leitura-123");

        var resultado = await cliente.CallToolAsync(
            "registrar_nota",
            new Dictionary<string, object?> { ["texto"] = "nota proibida" });

        Assert.True(resultado.IsError);
    }

    [Fact]
    public async Task Admin_RegistraEListaNota()
    {
        await using var cliente = await ConectarAsync("estudo-segredo-123");
        var texto = $"nota de teste {Guid.NewGuid():N}";

        await cliente.CallToolAsync(
            "registrar_nota",
            new Dictionary<string, object?> { ["texto"] = texto });

        var lista = await cliente.CallToolAsync("listar_notas");

        Assert.Contains(texto, Texto(lista));
    }
}