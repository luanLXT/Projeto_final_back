namespace TaskFlow.Domain.Entities;

/// <summary>Pessoa que usa o sistema. Dona das próprias tarefas e categorias.</summary>
public class Usuario
{
    /// <summary>RN04: número de erros seguidos que bloqueia a conta.</summary>
    public const int MaxTentativasLogin = 5;

    /// <summary>RN04: tempo que a conta fica bloqueada.</summary>
    public static readonly TimeSpan DuracaoBloqueio = TimeSpan.FromMinutes(15);

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    /// <summary>RN03: somente o hash da senha é guardado, nunca o texto puro.</summary>
    public string SenhaHash { get; private set; } = string.Empty;

    public int TentativasLoginFalhas { get; private set; }
    public DateTime? BloqueadoAteUtc { get; private set; }
    public DateTime CriadoEmUtc { get; private set; }

    private Usuario() { } // usado pelo EF Core

    public Usuario(string nome, string email, string senhaHash, DateTime agoraUtc)
    {
        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Email = NormalizarEmail(email);
        SenhaHash = senhaHash;
        CriadoEmUtc = agoraUtc;
    }

    public static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();

    public bool EstaBloqueado(DateTime agoraUtc) => BloqueadoAteUtc.HasValue && BloqueadoAteUtc.Value > agoraUtc;

    /// <summary>RN04: registra uma senha errada; na 5ª seguida, bloqueia por 15 minutos.</summary>
    public void RegistrarFalhaLogin(DateTime agoraUtc)
    {
        TentativasLoginFalhas++;
        if (TentativasLoginFalhas < MaxTentativasLogin) return;

        BloqueadoAteUtc = agoraUtc.Add(DuracaoBloqueio);
        TentativasLoginFalhas = 0;
    }

    /// <summary>Login correto zera o contador de erros.</summary>
    public void RegistrarLoginComSucesso()
    {
        TentativasLoginFalhas = 0;
        BloqueadoAteUtc = null;
    }

    public void AtualizarPerfil(string nome, string email)
    {
        Nome = nome.Trim();
        Email = NormalizarEmail(email);
    }

    public void AlterarSenha(string novoHash) => SenhaHash = novoHash;
}
