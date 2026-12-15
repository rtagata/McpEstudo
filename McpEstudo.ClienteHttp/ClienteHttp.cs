using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace McpEstudo.ClienteHttp;

// ============================================================
// PASSO 4 - CLIENTE TESTANDO AUTORIZACAO
// Chave de leitura so consulta a hora e e barrada em somar.
// Chave admin chama tudo. Autenticacao diz quem e,
// autorizacao decide o que cada papel pode fazer.
// ============================================================
public static class ClienteHttp
{
    public static async Task ExecutarAsync()
    {
        await TestarChaveAsync("leitura", "chave-leitura-123");
        Console.WriteLine();
        await TestarChaveAsync("admin", "estudo-segredo-123");
    }

    private static async Task TestarChaveAsync(string papel, string chave)
    {
        Console.WriteLine($"=== Papel: {papel} ===");

        var opcoes = new HttpClientTransportOptions
        {
            Endpoint = new Uri("http://localhost:5100/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp,
            AdditionalHeaders = new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {chave}"
            }
        };

        await using var transporte = new HttpClientTransport(opcoes);
        await using var cliente = await McpClient.CreateAsync(transporte);

        var hora = await cliente.CallToolAsync("obter_hora_atual");
        Console.WriteLine($"obter_hora_atual = {TextoDoResultado(hora)}");

        var soma = await cliente.CallToolAsync(
            "somar",
            new Dictionary<string, object?> { ["a"] = 10, ["b"] = 20 });

        Console.WriteLine(soma.IsError == true
            ? $"somar(10, 20) NEGADO: {TextoDoResultado(soma)}"
            : $"somar(10, 20) = {TextoDoResultado(soma)}");
        
        var registro = await cliente.CallToolAsync(
            "registrar_nota",
            new Dictionary<string, object?> { ["texto"] = $"Nota do papel {papel}" });

        Console.WriteLine(registro.IsError == true
            ? $"registrar_nota NEGADO para {papel}"
            : TextoDoResultado(registro));

        var lista = await cliente.CallToolAsync("listar_notas");
        Console.WriteLine("listar_notas:");
        Console.WriteLine(TextoDoResultado(lista));
        
        if (papel == "admin")
        {
            Console.WriteLine();
            Console.WriteLine("Testando timeout: operacao de 10s, limite de 2s...");

            using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(2));

            try
            {
                var lenta = await cliente.CallToolAsync(
                    "operacao_lenta",
                    new Dictionary<string, object?> { ["segundos"] = 10 },
                    cancellationToken: limite.Token);

                Console.WriteLine(TextoDoResultado(lenta));
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Cliente desistiu apos 2s: timeout, chamada cancelada.");
            }

            var prova = await cliente.CallToolAsync(
                "somar",
                new Dictionary<string, object?> { ["a"] = 1, ["b"] = 2 });

            Console.WriteLine($"Servidor continua vivo, somar(1, 2) = {TextoDoResultado(prova)}");
        }
    }

    private static string TextoDoResultado(CallToolResult resultado)
        => string.Join(" ", resultado.Content.OfType<TextContentBlock>().Select(c => c.Text));
}