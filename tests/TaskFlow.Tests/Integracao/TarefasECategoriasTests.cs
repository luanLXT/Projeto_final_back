using FluentAssertions;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Tests.Integracao;

public class TarefasECategoriasTests : IDisposable
{
    private readonly CenarioComDoisUsuarios _cenario = new();

    public TarefasECategoriasTests() => _cenario.LogarComo(_cenario.Ana);

    public void Dispose() => _cenario.Dispose();

    [Fact(DisplayName = "RB07/RN12: filtro de atrasadas e resumo do painel batem com a regra")]
    public async Task FiltroDeAtrasadasEResumo_ConsideramSomenteVencidasNaoConcluidas()
    {
        var vencendoAmanha = await _cenario.Tarefas.CriarAsync(
            new CriarTarefaRequest("Vence amanhã", DataVencimento: _cenario.DataHora.Hoje.AddDays(1)));
        var concluida = await _cenario.Tarefas.CriarAsync(
            new CriarTarefaRequest("Vence amanhã, mas concluída", DataVencimento: _cenario.DataHora.Hoje.AddDays(1)));
        await _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Sem prazo"));
        await _cenario.Tarefas.AlterarStatusAsync(concluida.Id, new AlterarStatusRequest(StatusTarefa.EmAndamento));
        await _cenario.Tarefas.AlterarStatusAsync(concluida.Id, new AlterarStatusRequest(StatusTarefa.Concluida));

        _cenario.DataHora.Avancar(TimeSpan.FromDays(3)); // o tempo passa: os prazos vencem

        var atrasadas = await _cenario.Tarefas.ListarAsync(new TarefaFiltro { Atrasadas = true });
        atrasadas.Should().ContainSingle().Which.Id.Should().Be(vencendoAmanha.Id);

        var resumo = await _cenario.Dashboard.ObterResumoAsync();
        resumo.Should().BeEquivalentTo(new { Total = 3, Pendentes = 2, EmAndamento = 0, Concluidas = 1, Atrasadas = 1 });
    }

    [Fact(DisplayName = "RB07: ordenação por prioridade decrescente coloca Alta primeiro")]
    public async Task OrdenarPorPrioridadeDesc_RetornaAltaMediaBaixa()
    {
        await _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Baixa", Prioridade: Prioridade.Baixa));
        await _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Alta", Prioridade: Prioridade.Alta));
        await _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Media"));

        var lista = await _cenario.Tarefas.ListarAsync(new TarefaFiltro
        {
            OrdenarPor = OrdenarTarefasPor.Prioridade,
            Direcao = DirecaoOrdenacao.Desc,
        });

        lista.Select(t => t.Prioridade).Should().ContainInOrder(Prioridade.Alta, Prioridade.Media, Prioridade.Baixa);
    }

    [Fact(DisplayName = "RN15: categoria com tarefas não pode ser excluída; sem tarefas, pode")]
    public async Task ExcluirCategoria_ComTarefas_LancaConflictException()
    {
        var categoria = await _cenario.Categorias.CriarAsync(new CategoriaRequest("Faculdade"));
        var tarefa = await _cenario.Tarefas.CriarAsync(new CriarTarefaRequest("Prova", CategoriaId: categoria.Id));

        await FluentActions.Awaiting(() => _cenario.Categorias.ExcluirAsync(categoria.Id))
            .Should().ThrowAsync<ConflictException>();

        await _cenario.Tarefas.ExcluirAsync(tarefa.Id);
        await _cenario.Categorias.ExcluirAsync(categoria.Id);

        (await _cenario.Categorias.ListarAsync()).Should().BeEmpty();
    }

    [Fact(DisplayName = "RN15: nome de categoria duplicado (sem diferenciar maiúsculas) é rejeitado")]
    public async Task CriarCategoria_NomeDuplicado_LancaConflictException()
    {
        await _cenario.Categorias.CriarAsync(new CategoriaRequest("Faculdade"));

        var criar = () => _cenario.Categorias.CriarAsync(new CategoriaRequest("  FACULDADE "));

        await criar.Should().ThrowAsync<ConflictException>();
    }
}
