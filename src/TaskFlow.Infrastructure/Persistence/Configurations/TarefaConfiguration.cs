using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Persistence.Configurations;

public class TarefaConfiguration : IEntityTypeConfiguration<Tarefa>
{
    public void Configure(EntityTypeBuilder<Tarefa> builder)
    {
        builder.ToTable("Tarefas");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Titulo).HasMaxLength(Tarefa.TituloTamanhoMaximo).IsRequired();
        builder.Property(t => t.Descricao).HasMaxLength(Tarefa.DescricaoTamanhoMaximo);

        // Enums gravados como texto ("Pendente", "Alta") para o banco ficar legível.
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Prioridade).HasConversion<string>().HasMaxLength(10);

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(t => t.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // RN15: Restrict impede excluir no banco uma categoria que ainda tem tarefas.
        builder.HasOne(t => t.Categoria)
            .WithMany(c => c.Tarefas)
            .HasForeignKey(t => t.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.UsuarioId, t.Status });
        builder.HasIndex(t => new { t.UsuarioId, t.DataVencimento });
    }
}
