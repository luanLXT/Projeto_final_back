using FluentAssertions;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Tests.Integracao;

/// <summary>RN06: cada usuário só vê e altera os próprios dados; o resto "não existe" (404).</summary>
public class IsolamentoEntreUsuariosTests : IDisposable
{
    private readonly CenarioComDoisUsuarios _cenario = new();

    public void Dispose() => _cenario.Dispose();

    private async Task<TarefaResponse> CriarTarefaDaAnaAsync()
    {
        _cenario.LogarComo(_cenario.Ana);
        return await _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Tarefa da Ana"));
    }

    [Fact(DisplayName = "RN06: usuário não consegue ver, editar, mudar status nem excluir a tarefa de outro")]
    public async Task OutroUsuario_NaoAcessaTarefaDaAna()
    {
        var tarefaDaAna = await CriarTarefaDaAnaAsync();
        _cenario.LogarComo(_cenario.Bruno);

        await FluentActions.Awaiting(() => _cenario.Tarefas.ObterAsync(tarefaDaAna.Id))
            .Should().ThrowAsync<NotFoundException>();
        await FluentActions.Awaiting(() => _cenario.Tarefas.AtualizarAsync(tarefaDaAna.Id,
                new AtualizarTarefaRequest("Invadida", null, Prioridade.Alta, null, null)))
            .Should().ThrowAsync<NotFoundException>();
        await FluentActions.Awaiting(() => _cenario.Tarefas.AlterarStatusAsync(tarefaDaAna.Id,
                new AlterarStatusRequest(StatusTarefa.EmAndamento)))
            .Should().ThrowAsync<NotFoundException>();
        await FluentActions.Awaiting(() => _cenario.Tarefas.ExcluirAsync(tarefaDaAna.Id))
            .Should().ThrowAsync<NotFoundException>();

        (await _cenario.Tarefas.ListarAsync(new TarefaFiltro())).Should().BeEmpty();
        (await _cenario.Dashboard.ObterResumoAsync()).Total.Should().Be(0);

        _cenario.LogarComo(_cenario.Ana);
        var aindaIntacta = await _cenario.Tarefas.ObterAsync(tarefaDaAna.Id);
        aindaIntacta.Titulo.Should().Be("Tarefa da Ana");
        aindaIntacta.Status.Should().Be(StatusTarefa.Pendente);
    }

    [Fact(DisplayName = "RN06: usuário não pode usar a categoria de outro em suas tarefas")]
    public async Task OutroUsuario_NaoUsaCategoriaDaAna()
    {
        _cenario.LogarComo(_cenario.Ana);
        var categoriaDaAna = await _cenario.Categorias.CriarAsync(new CategoriaRequest("Faculdade"));

        _cenario.LogarComo(_cenario.Bruno);
        var criar = () => _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Tarefa do Bruno", CategoriaId: categoriaDaAna.Id));

        await criar.Should().ThrowAsync<NotFoundException>();
        (await _cenario.Categorias.ListarAsync()).Should().BeEmpty();
    }

    [Fact(DisplayName = "RN15: o mesmo nome de categoria pode existir para usuários diferentes")]
    public async Task NomeDeCategoria_EhUnicoSomenteDentroDoUsuario()
    {
        _cenario.LogarComo(_cenario.Ana);
        await _cenario.Categorias.CriarAsync(new CategoriaRequest("Trabalho"));

        _cenario.LogarComo(_cenario.Bruno);
        var daBruno = await _cenario.Categorias.CriarAsync(new CategoriaRequest("Trabalho"));

        daBruno.Nome.Should().Be("Trabalho");
    }
}
