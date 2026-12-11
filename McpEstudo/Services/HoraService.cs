namespace McpEstudo.Services;

public sealed class HoraService
{
    public string ObterHoraAtual()
    {
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }
}