using FluentValidation;
using Microsoft.Extensions.Logging;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.DTOs.Usuarios;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

public interface IAuthService
{
    Task<UsuarioResponse> RegistrarAsync(RegistrarUsuarioRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

/// <summary>Cadastro e login (RB01, RB02, RN01 a RN05).</summary>
public class AuthService(
    IUsuarioRepository usuarios,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IDataHora dataHora,
    IValidator<RegistrarUsuarioRequest> registrarValidator,
    IValidator<LoginRequest> loginValidator,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<UsuarioResponse> RegistrarAsync(RegistrarUsuarioRequest request, CancellationToken ct = default)
    {
        await registrarValidator.ValidateAndThrowAsync(request, ct);

        var email = Usuario.NormalizarEmail(request.Email);
        if (await usuarios.EmailEmUsoAsync(email, ct: ct))
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        var usuario = new Usuario(request.Nome, email, passwordHasher.GerarHash(request.Senha), dataHora.AgoraUtc);
        await usuarios.AdicionarAsync(usuario, ct);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        logger.LogInformation("Usuário {UsuarioId} cadastrado.", usuario.Id);
        return UsuarioResponse.De(usuario);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        await loginValidator.ValidateAndThrowAsync(request, ct);

        var usuario = await usuarios.ObterPorEmailAsync(Usuario.NormalizarEmail(request.Email), ct)
            ?? throw new InvalidCredentialsException();

        var agora = dataHora.AgoraUtc;
        GarantirContaDesbloqueada(usuario, agora);

        if (!passwordHasher.Verificar(request.Senha, usuario.SenhaHash))
        {
            await RegistrarFalhaAsync(usuario, agora, ct);
            GarantirContaDesbloqueada(usuario, agora); // a 5ª falha já bloqueia (RN04)
            throw new InvalidCredentialsException();
        }

        usuario.RegistrarLoginComSucesso();
        await unitOfWork.SalvarAlteracoesAsync(ct);

        var token = tokenService.Gerar(usuario);
        logger.LogInformation("Usuário {UsuarioId} fez login.", usuario.Id);
        return new AuthResponse(token.Token, token.ExpiraEmUtc, UsuarioResponse.De(usuario));
    }

    private static void GarantirContaDesbloqueada(Usuario usuario, DateTime agora)
    {
        if (usuario.EstaBloqueado(agora))
            throw new AccountLockedException(usuario.BloqueadoAteUtc!.Value);
    }

    private async Task RegistrarFalhaAsync(Usuario usuario, DateTime agora, CancellationToken ct)
    {
        usuario.RegistrarFalhaLogin(agora);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        if (usuario.EstaBloqueado(agora))
            logger.LogWarning("Usuário {UsuarioId} bloqueado até {BloqueadoAte} por excesso de tentativas.",
                usuario.Id, usuario.BloqueadoAteUtc);
    }
}
