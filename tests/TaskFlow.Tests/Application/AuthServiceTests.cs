using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Application.Validators;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Infrastructure.Security;
using TaskFlow.Tests.Fakes;

namespace TaskFlow.Tests.Application;

public class AuthServiceTests
{
    private const string SenhaCorreta = "Senha123";

    private readonly IUsuarioRepository _usuarios = Substitute.For<IUsuarioRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
    private readonly IPasswordHasher _hasher = new BCryptPasswordHasher();
    private readonly DataHoraFixa _dataHora = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _tokenService.Gerar(Arg.Any<Usuario>()).Returns(new TokenGerado("token-de-teste", _dataHora.AgoraUtc.AddHours(1)));

        _service = new AuthService(
            _usuarios, _unitOfWork, _hasher, _tokenService, _dataHora,
            new RegistrarUsuarioRequestValidator(), new LoginRequestValidator(),
            NullLogger<AuthService>.Instance);
    }

    [Fact(DisplayName = "RN03: a senha é salva como hash BCrypt, nunca em texto puro")]
    public async Task Registrar_SalvaSomenteOHashDaSenha()
    {
        Usuario? salvo = null;
        await _usuarios.AdicionarAsync(Arg.Do<Usuario>(u => salvo = u), Arg.Any<CancellationToken>());

        await _service.RegistrarAsync(new RegistrarUsuarioRequest("Ana", "ana@exemplo.com", SenhaCorreta));

        salvo.Should().NotBeNull();
        salvo!.SenhaHash.Should().NotBe(SenhaCorreta).And.StartWith("$2");
        _hasher.Verificar(SenhaCorreta, salvo.SenhaHash).Should().BeTrue();
        await _unitOfWork.Received(1).SalvarAlteracoesAsync(Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "RN01: e-mail já cadastrado é rejeitado com conflito")]
    public async Task Registrar_EmailDuplicado_LancaConflictException()
    {
        _usuarios.EmailEmUsoAsync("ana@exemplo.com", null, Arg.Any<CancellationToken>()).Returns(true);

        var registrar = () => _service.RegistrarAsync(new RegistrarUsuarioRequest("Ana", "ANA@exemplo.com", SenhaCorreta));

        await registrar.Should().ThrowAsync<ConflictException>();
        await _usuarios.DidNotReceive().AdicionarAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>());
    }

    [Theory(DisplayName = "RN02: senha precisa de 8+ caracteres, com letra e número")]
    [InlineData("Abc123")]       // curta
    [InlineData("SomenteLetras")] // sem número
    [InlineData("12345678")]     // sem letra
    public async Task Registrar_SenhaFraca_LancaValidationException(string senha)
    {
        var registrar = () => _service.RegistrarAsync(new RegistrarUsuarioRequest("Ana", "ana@exemplo.com", senha));

        (await registrar.Should().ThrowAsync<ValidationException>())
            .Which.Errors.Should().Contain(e => e.PropertyName == "Senha");
    }

    [Fact(DisplayName = "RN04: após 5 logins errados a conta fica bloqueada, mesmo com a senha certa")]
    public async Task Login_CincoSenhasErradas_BloqueiaConta()
    {
        var usuario = new Usuario("Ana", "ana@exemplo.com", _hasher.GerarHash(SenhaCorreta), _dataHora.AgoraUtc);
        _usuarios.ObterPorEmailAsync("ana@exemplo.com", Arg.Any<CancellationToken>()).Returns(usuario);
        var senhaErrada = new LoginRequest("ana@exemplo.com", "Errada999");

        for (var i = 0; i < 4; i++)
            await FluentActions.Awaiting(() => _service.LoginAsync(senhaErrada))
                .Should().ThrowAsync<InvalidCredentialsException>();

        await FluentActions.Awaiting(() => _service.LoginAsync(senhaErrada))
            .Should().ThrowAsync<AccountLockedException>();

        await FluentActions.Awaiting(() => _service.LoginAsync(new LoginRequest("ana@exemplo.com", SenhaCorreta)))
            .Should().ThrowAsync<AccountLockedException>();

        _dataHora.Avancar(TimeSpan.FromMinutes(15));
        var resposta = await _service.LoginAsync(new LoginRequest("ana@exemplo.com", SenhaCorreta));
        resposta.Token.Should().Be("token-de-teste");
    }

    [Fact(DisplayName = "RB02: e-mail inexistente responde credenciais inválidas")]
    public async Task Login_EmailInexistente_LancaInvalidCredentialsException()
    {
        var login = () => _service.LoginAsync(new LoginRequest("ninguem@exemplo.com", SenhaCorreta));

        await login.Should().ThrowAsync<InvalidCredentialsException>();
    }
}
