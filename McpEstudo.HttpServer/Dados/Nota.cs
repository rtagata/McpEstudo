namespace McpEstudo.HttpServer.Dados;

// ============================================================
// PASSO 5 - ENTIDADE NOTA
// Classe C# que o EF Core traduz para tabela no SQLite.
// Cada nota registrada pela ferramenta vira uma linha.
// ============================================================
public sealed class Nota
{
    public int Id { get; set; }
    public string Texto { get; set; } = "";
    public DateTime CriadaEm { get; set; }
}