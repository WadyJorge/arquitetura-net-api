using Microsoft.EntityFrameworkCore;
using Shared;

public class VotacaoContext : DbContext
{
    public VotacaoContext(DbContextOptions<VotacaoContext> options) : base(options) { }

    public DbSet<OpcaoVoto> Opcoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Semeando dados iniciais (Seed)
        modelBuilder.Entity<OpcaoVoto>().HasData(
            new OpcaoVoto { Id = 1, Nome = "Candidato A (Azul)" },
            new OpcaoVoto { Id = 2, Nome = "Candidato B (Vermelho)" },
            new OpcaoVoto { Id = 3, Nome = "Candidato C (Verde)" }
        );
    }
}
