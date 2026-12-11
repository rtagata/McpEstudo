using McpEstudo.Services;
using McpEstudo.Tools;
using Xunit;

namespace McpEstudo.Tests;

public sealed class FerramentasEstudoTests
{
    private readonly FerramentasEstudo _ferramentas = new(new HoraService());

    [Fact]
    public void Somar_DeveSomarDoisNumeros()
    {
        var resultado = _ferramentas.Somar(10, 20);
        Assert.Equal(30, resultado);
    }

    [Fact]
    public void Somar_DeveBarrarNumeroForaDoLimite()
    {
        Assert.Throws<ArgumentException>(() => _ferramentas.Somar(5000, 10));
    }

    [Fact]
    public void Dividir_DeveDividirDoisNumeros()
    {
        var resultado = _ferramentas.Dividir(10, 2);
        Assert.Equal(5, resultado);
    }

    [Fact]
    public void Dividir_DeveBarrarDivisaoPorZero()
    {
        Assert.Throws<ArgumentException>(() => _ferramentas.Dividir(10, 0));
    }

    [Fact]
    public void ObterHoraAtual_DeveDevolverDataEHora()
    {
        var resultado = _ferramentas.ObterHoraAtual();
        Assert.False(string.IsNullOrWhiteSpace(resultado));
    }
}