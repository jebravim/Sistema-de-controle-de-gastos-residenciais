using GastosResidenciais.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GastosResidenciais.Api.Data;

/// <summary>
/// Contexto do Entity Framework Core responsável por mapear as entidades do
/// domínio para o banco SQLite e por gerenciar a persistência dos dados
/// (o arquivo gastos.db é criado na pasta da aplicação e sobrevive a reinícios,
/// atendendo ao requisito de persistência após fechar a aplicação).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(200);

            // Relacionamento 1:N entre Pessoa e Transacao.
            // DeleteBehavior.Cascade garante, no nível do próprio banco de dados,
            // que ao remover uma Pessoa todas as suas Transacoes sejam removidas
            // junto — exigência explícita da especificação do sistema.
            entity.HasMany(p => p.Transacoes)
                  .WithOne(t => t.Pessoa)
                  .HasForeignKey(t => t.PessoaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Descricao).IsRequired().HasMaxLength(300);
            entity.Property(t => t.Valor).HasColumnType("decimal(18,2)");

            // Enum armazenado como texto ("Despesa"/"Receita") em vez de número,
            // para deixar o conteúdo do banco legível e evitar bugs silenciosos
            // caso a ordem do enum mude no futuro.
            entity.Property(t => t.Tipo)
                  .HasConversion<string>()
                  .HasMaxLength(20);
        });
    }
}
