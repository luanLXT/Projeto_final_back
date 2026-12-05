using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.DTOs.Usuarios;
using TaskFlow.Application.Services;

namespace TaskFlow.API.Controllers;

/// <summary>Cadastro de conta e login.</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[Produces("application/json")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Cria uma conta de usuário (RB01).</summary>
    /// <remarks>
    /// Regras: e-mail único (RN01); senha com no mínimo 8 caracteres, pelo menos uma letra e um número (RN02).
    /// A senha é guardada somente como hash BCrypt (RN03).
    /// </remarks>
    /// <response code="201">Conta criada.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="409">E-mail já cadastrado.</response>
    [HttpPost("register")]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Registrar(RegistrarUsuarioRequest request, CancellationToken ct)
    {
        var usuario = await authService.RegistrarAsync(request, ct);
        return Created("/api/usuarios/me", usuario);
    }

    /// <summary>Faz login e devolve um token JWT válido por 1 hora (RB02, RN05).</summary>
    /// <remarks>
    /// Copie o valor de "token" e use no botão "Authorize" do Swagger.
    /// Após 5 senhas erradas seguidas, a conta fica bloqueada por 15 minutos (RN04).
    /// </remarks>
    /// <response code="200">Login realizado.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">E-mail ou senha incorretos.</response>
    /// <response code="423">Conta bloqueada temporariamente.</response>
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status423Locked)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await authService.LoginAsync(request, ct));
}
