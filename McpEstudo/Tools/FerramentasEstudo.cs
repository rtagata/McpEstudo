using System.ComponentModel;
using McpEstudo.Services;
using ModelContextProtocol.Server;

namespace McpEstudo.Tools;

[McpServerToolType]
public sealed class FerramentasEstudo
{
    private readonly HoraService _horaService;

    public FerramentasEstudo(HoraService horaService)
    {
        _horaService = horaService;
    }
    
    [McpServerTool, Description("Soma dois números inteiros de -1000 a 1000. Use quando o usuário pedir para somar.")]
    public int Somar(
        [Description("Primeiro número, de -1000 a 1000")] int a,
        [Description("Segundo número, de -1000 a 1000")] int b)
    {
        if (a < -1000 || a > 1000)
            throw new ArgumentException("O primeiro número deve estar entre -1000 e 1000.");

        if (b < -1000 || b > 1000)
            throw new ArgumentException("O segundo número deve estar entre -1000 e 1000.");

        return a + b;
    }

    [McpServerTool, Description("Divide o primeiro número pelo segundo. Use quando o usuário pedir para dividir.")]
    public double Dividir(
        [Description("Número que será dividido")] double a,
        [Description("Divisor, não pode ser zero")] double b)
    {
        if (b == 0)
            throw new ArgumentException("Não é possível dividir por zero.");

        return a / b;
    }

    [McpServerTool, Description("Devolve a data e a hora atual do computador onde o servidor está rodando.")]
    public string ObterHoraAtual()
    {
        return _horaService.ObterHoraAtual();
    }
}