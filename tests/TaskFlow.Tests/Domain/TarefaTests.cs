using FluentAssertions;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Tests.Fakes;

namespace TaskFlow.Tests.Domain;

public class TarefaTests
{
    private static readonly DateTime Agora = DataHoraFixa.Padrao;
    private static readonly DateOnly Hoje = DateOnly.FromDateTime(Agora);

    private static Tarefa NovaTarefa(DateOnly? vencimento = null, Prioridade? prioridade = null) =>
        new(Guid.NewGuid(), "Estudar C#", null, prioridade, vencimento, null, Agora, Hoje);

    private static Tarefa TarefaConcluida()
    {
        var tarefa = NovaTarefa();
        tarefa.AlterarStatus(StatusTarefa.EmAndamento, Agora);
        tarefa.AlterarStatus(StatusTarefa.Concluida, Agora);
        return tarefa;
    }

    [Fact(DisplayName = "RN08: nova tarefa começa Pendente e, sem prioridade, é Média")]
    public void NovaTarefa_SemPrioridade_ComecaPendenteComPrioridadeMedia()
    {
        var tarefa = NovaTarefa();

        tarefa.Status.Should().Be(StatusTarefa.Pendente);
        tarefa.Prioridade.Should().Be(Prioridade.Media);
        tarefa.ConcluidaEmUtc.Should().BeNull();
    }

    [Fact(DisplayName = "RN08: prioridade informada é respeitada")]
    public void NovaTarefa_ComPrioridade_UsaPrioridadeInformada()
    {
        NovaTarefa(prioridade: Prioridade.Alta).Prioridade.Should().Be(Prioridade.Alta);
    }

    [Fact(DisplayName = "RN09: vencimento anterior a hoje é rejeitado na criação")]
    public void NovaTarefa_VencimentoNoPassado_LancaBusinessRuleException()
    {
        var criar = () => NovaTarefa(vencimento: Hoje.AddDays(-1));

        criar.Should().Throw<BusinessRuleException>().WithMessage("*vencimento*");
    }

    [Fact(DisplayName = "RN09: vencimento hoje é aceito")]
    public void NovaTarefa_VencimentoHoje_EhAceito()
    {
        NovaTarefa(vencimento: Hoje).DataVencimento.Should().Be(Hoje);
    }

    [Theory(DisplayName = "RN07: título deve ter de 3 a 100 caracteres")]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("   ")]
    public void NovaTarefa_TituloInvalido_LancaBusinessRuleException(string titulo)
    {
        var criar = () => new Tarefa(Guid.NewGuid(), titulo, null, null, null, null, Agora, Hoje);

        criar.Should().Throw<BusinessRuleException>().WithMessage("*título*");
    }

    [Theory(DisplayName = "RN12: atrasada = vencimento no passado e status diferente de Concluída")]
    [InlineData(-1, StatusTarefa.Pendente, true)]
    [InlineData(-1, StatusTarefa.EmAndamento, true)]
    [InlineData(-1, StatusTarefa.Concluida, false)]
    [InlineData(0, StatusTarefa.Pendente, false)]
    [InlineData(1, StatusTarefa.Pendente, false)]
    public void IsAtrasada_CalculaConformeVencimentoEStatus(int diasAposHoje, StatusTarefa status, bool esperado)
    {
        var tarefa = NovaTarefa(vencimento: Hoje.AddDays(Math.Max(diasAposHoje, 0)));
        if (status >= StatusTarefa.EmAndamento) tarefa.AlterarStatus(StatusTarefa.EmAndamento, Agora);
        if (status == StatusTarefa.Concluida) tarefa.AlterarStatus(StatusTarefa.Concluida, Agora);

        // Para simular um prazo vencido, "o tempo passa": consultamos a partir de alguns dias depois.
        var diaDaConsulta = diasAposHoje < 0 ? Hoje.AddDays(-diasAposHoje) : Hoje;

        tarefa.IsAtrasada(diaDaConsulta).Should().Be(esperado);
    }

    [Fact(DisplayName = "RN12: tarefa sem vencimento nunca fica atrasada")]
    public void IsAtrasada_SemVencimento_RetornaFalse()
    {
        NovaTarefa().IsAtrasada(Hoje.AddYears(1)).Should().BeFalse();
    }

    [Fact(DisplayName = "RN13: tarefa concluída não pode ser editada")]
    public void Editar_TarefaConcluida_LancaBusinessRuleException()
    {
        var tarefa = TarefaConcluida();

        var editar = () => tarefa.Editar("Novo título", null, Prioridade.Alta, null, null, Agora);

        editar.Should().Throw<BusinessRuleException>().WithMessage("*concluída*");
        tarefa.Titulo.Should().Be("Estudar C#");
    }

    [Fact(DisplayName = "RN13: depois de reaberta, a tarefa pode ser editada")]
    public void Editar_TarefaReaberta_AtualizaDados()
    {
        var tarefa = TarefaConcluida();
        tarefa.AlterarStatus(StatusTarefa.Pendente, Agora);

        tarefa.Editar("Novo título", "Detalhes", Prioridade.Alta, Hoje.AddDays(2), null, Agora);

        tarefa.Titulo.Should().Be("Novo título");
        tarefa.Prioridade.Should().Be(Prioridade.Alta);
    }

    [Fact(DisplayName = "RN10/RN11: ciclo Pendente → EmAndamento → Concluida registra a conclusão; reabrir limpa")]
    public void AlterarStatus_CicloCompleto_RegistraEDesfazConclusao()
    {
        var tarefa = NovaTarefa();

        tarefa.AlterarStatus(StatusTarefa.EmAndamento, Agora);
        tarefa.AlterarStatus(StatusTarefa.Concluida, Agora.AddHours(2));

        tarefa.Status.Should().Be(StatusTarefa.Concluida);
        tarefa.ConcluidaEmUtc.Should().Be(Agora.AddHours(2));

        tarefa.AlterarStatus(StatusTarefa.Pendente, Agora.AddHours(3));

        tarefa.Status.Should().Be(StatusTarefa.Pendente);
        tarefa.ConcluidaEmUtc.Should().BeNull();
    }

    [Theory(DisplayName = "RN10: transições fora da ordem são rejeitadas")]
    [InlineData(StatusTarefa.Pendente, StatusTarefa.Concluida)]
    [InlineData(StatusTarefa.Pendente, StatusTarefa.Pendente)]
    [InlineData(StatusTarefa.EmAndamento, StatusTarefa.Pendente)]
    [InlineData(StatusTarefa.Concluida, StatusTarefa.EmAndamento)]
    public void AlterarStatus_TransicaoInvalida_LancaBusinessRuleException(StatusTarefa atual, StatusTarefa novo)
    {
        var tarefa = NovaTarefa();
        if (atual >= StatusTarefa.EmAndamento) tarefa.AlterarStatus(StatusTarefa.EmAndamento, Agora);
        if (atual == StatusTarefa.Concluida) tarefa.AlterarStatus(StatusTarefa.Concluida, Agora);

        var alterar = () => tarefa.AlterarStatus(novo, Agora);

        alterar.Should().Throw<BusinessRuleException>();
        tarefa.Status.Should().Be(atual);
    }
}
