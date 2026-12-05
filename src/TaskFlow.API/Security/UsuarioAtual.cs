using System.IdentityModel.Tokens.Jwt;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.API.Security;

/// <summary>Lê o id do usuário logado do claim "sub" do token JWT da requisição atual.</summary>
public class UsuarioAtual(IHttpContextAccessor httpContextAccessor) : IUsuarioAtual
{
    public Guid Id
    {
        get
        {
            var sub = httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return Guid.TryParse(sub, out var id)
                ? id
                : throw new UnauthorizedAccessException("Usuário não autenticado.");
        }
    }
}
