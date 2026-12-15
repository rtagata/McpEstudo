using Microsoft.EntityFrameworkCore;

namespace McpEstudo.HttpServer.Dados;

// ============================================================
// PASSO 5 - CONTEXTO DO BANCO
// DbContext e a ponte entre o C# e o SQLite: cada DbSet
// e uma tabela, consultas LINQ viram SQL por baixo.
// ============================================================
public sealed class EstudoDbContext : DbContext
{
    public EstudoDbContext(DbContextOptions<EstudoDbContext> opcoes)
        : base(opcoes)
    {
    }

    public DbSet<Nota> Notas => Set<Nota>();
}