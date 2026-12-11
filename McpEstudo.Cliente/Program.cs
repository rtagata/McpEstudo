using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

var transport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "McpEstudo",
    Command = @"C:\Program Files\dotnet\dotnet.exe",
    Arguments = [@"C:\Users\user\cSharp\McpEstudo\McpEstudo\bin\Debug\net10.0\McpEstudo.dll"]
});

await using var client = await McpClient.CreateAsync(transport);

Console.WriteLine("Ferramentas disponíveis:");
var tools = await client.ListToolsAsync();
foreach (var tool in tools)
{
    Console.WriteLine($"- {tool.Name}: {tool.Description}");
}

Console.WriteLine();
Console.WriteLine("Chamando somar(10, 20)...");
var result = await client.CallToolAsync("somar", new Dictionary<string, object?> { ["a"] = 10, ["b"] = 20 });
foreach (var content in result.Content)
{
    if (content is TextContentBlock text)
        Console.WriteLine($"Resultado: {text.Text}");
}