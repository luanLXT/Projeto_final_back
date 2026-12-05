namespace TaskFlow.Infrastructure.Security;

/// <summary>Configurações do JWT, lidas da seção "Jwt" do appsettings ou de variáveis de ambiente.</summary>
public class JwtSettings
{
    public const string Secao = "Jwt";
    public const int TamanhoMinimoChave = 32;

    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = "TaskFlow";
    public string Audience { get; init; } = "TaskFlow";

    /// <summary>RN05: a sessão expira em 1 hora.</summary>
    public int ExpiracaoMinutos { get; init; } = 60;
}
