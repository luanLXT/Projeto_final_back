using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Security;

/// <summary>Cria tokens JWT assinados com HMAC-SHA256 contendo o id, o nome e o e-mail do usuário.</summary>
public class JwtTokenService(IOptions<JwtSettings> options, IDataHora dataHora) : ITokenService
{
    private readonly JwtSettings _settings = options.Value;

    public TokenGerado Gerar(Usuario usuario)
    {
        var agora = dataHora.AgoraUtc;
        var expiraEm = agora.AddMinutes(_settings.ExpiracaoMinutos);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

        var descricao = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            IssuedAt = agora,
            NotBefore = agora,
            Expires = expiraEm,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
            ]),
        };

        return new TokenGerado(new JsonWebTokenHandler().CreateToken(descricao), expiraEm);
    }
}
