using System.ComponentModel;
using McpEstudo.Services;
using ModelContextProtocol.Server;

namespace McpEstudo.Resources;

[McpServerResourceType]
public sealed class InfoRecurso
{
    private readonly HoraService _horaService;

    public InfoRecurso(HoraService horaService)
    {
        _horaService = horaService;
    }

    [McpServerResource(UriTemplate = "estudo://info-servidor", Name = "info-servidor", MimeType = "text/plain")]
    [Description("Informações do servidor McpEstudo, com versão, hora atual e lista de ferramentas.")]
    public string ObterInfoServidor()
    {
        return $"Servidor: McpEstudo\nVersão: intermediário\nHora atual: {_horaService.ObterHoraAtual()}\nFerramentas: somar, dividir, obter_hora_atual";
    }

    [McpServerResource(UriTemplate = "estudo://hora-atual", Name = "hora-atual", MimeType = "text/plain")]
    [Description("Data e hora atual do computador onde o servidor está rodando.")]
    public string ObterHoraAtualRecurso()
    {
        return _horaService.ObterHoraAtual();
    }
}