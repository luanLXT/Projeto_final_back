namespace TaskFlow.Domain.Entities;

/// <summary>Agrupamento de tarefas criado pelo usuário, ex.: Faculdade, Trabalho (RB10).</summary>
public class Categoria
{
    public const int NomeTamanhoMaximo = 50;

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public DateTime CriadaEmUtc { get; private set; }

    public ICollection<Tarefa> Tarefas { get; private set; } = new List<Tarefa>();

    private Categoria() { } // usado pelo EF Core

    public Categoria(Guid usuarioId, string nome, DateTime agoraUtc)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        Nome = nome.Trim();
        CriadaEmUtc = agoraUtc;
    }

    public void Renomear(string nome) => Nome = nome.Trim();
}
