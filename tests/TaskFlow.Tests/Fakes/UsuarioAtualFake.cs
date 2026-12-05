using TaskFlow.Application.Interfaces;

namespace TaskFlow.Tests.Fakes;

/// <summary>Simula o usuário logado; trocar o Id equivale a fazer login com outra conta.</summary>
public class UsuarioAtualFake : IUsuarioAtual
{
    public Guid Id { get; set; }
}
