using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Tests.Fakes;

namespace TaskFlow.Tests.Domain;

public class UsuarioTests
{
    private static readonly DateTime Agora = DataHoraFixa.Padrao;

    private static Usuario NovoUsuario() => new("Ana", "  Ana@Exemplo.COM ", "hash", Agora);

    [Fact(DisplayName = "RN01: e-mail é normalizado (minúsculas, sem espaços) para a checagem de unicidade")]
    public void NovoUsuario_NormalizaEmail()
    {
        NovoUsuario().Email.Should().Be("ana@exemplo.com");
    }

    [Fact(DisplayName = "RN04: 4 senhas erradas ainda não bloqueiam a conta")]
    public void RegistrarFalhaLogin_QuatroVezes_NaoBloqueia()
    {
        var usuario = NovoUsuario();

        for (var i = 0; i < 4; i++) usuario.RegistrarFalhaLogin(Agora);

        usuario.EstaBloqueado(Agora).Should().BeFalse();
        usuario.TentativasLoginFalhas.Should().Be(4);
    }

    [Fact(DisplayName = "RN04: a 5ª senha errada bloqueia por 15 minutos")]
    public void RegistrarFalhaLogin_CincoVezes_BloqueiaPorQuinzeMinutos()
    {
        var usuario = NovoUsuario();

        for (var i = 0; i < 5; i++) usuario.RegistrarFalhaLogin(Agora);

        usuario.EstaBloqueado(Agora).Should().BeTrue();
        usuario.EstaBloqueado(Agora.AddMinutes(14)).Should().BeTrue();
        usuario.EstaBloqueado(Agora.AddMinutes(15)).Should().BeFalse();
        usuario.BloqueadoAteUtc.Should().Be(Agora.AddMinutes(15));
    }

    [Fact(DisplayName = "RN04: login correto zera o contador de erros")]
    public void RegistrarLoginComSucesso_ZeraContador()
    {
        var usuario = NovoUsuario();
        for (var i = 0; i < 4; i++) usuario.RegistrarFalhaLogin(Agora);

        usuario.RegistrarLoginComSucesso();
        usuario.RegistrarFalhaLogin(Agora);

        usuario.TentativasLoginFalhas.Should().Be(1);
        usuario.EstaBloqueado(Agora).Should().BeFalse();
    }
}
