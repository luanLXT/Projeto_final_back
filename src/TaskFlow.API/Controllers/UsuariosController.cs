using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Usuarios;
using TaskFlow.Application.Services;

namespace TaskFlow.API.Controllers;

/// <summary>Perfil do usuário logado (RB12).</summary>
[ApiController]
[Route("api/usuarios")]
[Authorize]
[Produces("application/json")]
public class UsuariosController(IUsuarioService usuarioService) : ControllerBase
{
    /// <summary>Retorna os dados do usuário logado.</summary>
    /// <response code="200">Dados do perfil.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    [HttpGet("me")]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UsuarioResponse>> ObterPerfil(CancellationToken ct) =>
        Ok(await usuarioService.ObterPerfilAsync(ct));

    /// <summary>Atualiza nome, e-mail e, opcionalmente, a senha do usuário logado.</summary>
    /// <response code="200">Perfil atualizado.</response>
    /// <response code="400">Dados inválidos ou senha atual incorreta.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    /// <response code="409">E-mail já usado por outro usuário.</response>
    [HttpPut("me")]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> AtualizarPerfil(AtualizarPerfilRequest request, CancellationToken ct) =>
        Ok(await usuarioService.AtualizarPerfilAsync(request, ct));
}
