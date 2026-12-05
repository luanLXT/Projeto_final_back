using FluentValidation;
using TaskFlow.Application.DTOs.Usuarios;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

public interface IUsuarioService
{
    Task<UsuarioResponse> ObterPerfilAsync(CancellationToken ct = default);
    Task<UsuarioResponse> AtualizarPerfilAsync(AtualizarPerfilRequest request, CancellationToken ct = default);
}

/// <summary>Consulta e atualização do perfil do usuário logado (RB12).</summary>
public class UsuarioService(
    IUsuarioRepository usuarios,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IUsuarioAtual usuarioAtual,
    IValidator<AtualizarPerfilRequest> validator) : IUsuarioService
{
    public async Task<UsuarioResponse> ObterPerfilAsync(CancellationToken ct = default) =>
        UsuarioResponse.De(await ObterUsuarioLogadoAsync(ct));

    public async Task<UsuarioResponse> AtualizarPerfilAsync(AtualizarPerfilRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var usuario = await ObterUsuarioLogadoAsync(ct);

        var email = Usuario.NormalizarEmail(request.Email);
        if (await usuarios.EmailEmUsoAsync(email, usuario.Id, ct))
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        if (!string.IsNullOrEmpty(request.NovaSenha))
            TrocarSenha(usuario, request.SenhaAtual!, request.NovaSenha);

        usuario.AtualizarPerfil(request.Nome, email);
        await unitOfWork.SalvarAlteracoesAsync(ct);
        return UsuarioResponse.De(usuario);
    }

    private void TrocarSenha(Usuario usuario, string senhaAtual, string novaSenha)
    {
        if (!passwordHasher.Verificar(senhaAtual, usuario.SenhaHash))
            throw new BusinessRuleException("A senha atual está incorreta.");

        usuario.AlterarSenha(passwordHasher.GerarHash(novaSenha));
    }

    private async Task<Usuario> ObterUsuarioLogadoAsync(CancellationToken ct) =>
        await usuarios.ObterPorIdAsync(usuarioAtual.Id, ct) ?? throw new NotFoundException("Usuário não encontrado.");
}
