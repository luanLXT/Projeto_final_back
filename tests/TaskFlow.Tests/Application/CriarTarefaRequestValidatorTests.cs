using FluentAssertions;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Application.Validators;
using TaskFlow.Tests.Fakes;

namespace TaskFlow.Tests.Application;

public class CriarTarefaRequestValidatorTests
{
    private readonly DataHoraFixa _dataHora = new();
    private readonly CriarTarefaRequestValidator _validator;

    public CriarTarefaRequestValidatorTests() => _validator = new CriarTarefaRequestValidator(_dataHora);

    [Fact(DisplayName = "RN09: a API rejeita vencimento no passado com mensagem no campo dataVencimento")]
    public void VencimentoNoPassado_EhInvalido()
    {
        var resultado = _validator.Validate(new CriarTarefaRequest("Tarefa", DataVencimento: _dataHora.Hoje.AddDays(-1)));

        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CriarTarefaRequest.DataVencimento));
    }

    [Fact(DisplayName = "RN07: descrição acima de 500 caracteres é inválida")]
    public void DescricaoLonga_EhInvalida()
    {
        var resultado = _validator.Validate(new CriarTarefaRequest("Tarefa", new string('x', 501)));

        resultado.Errors.Should().ContainSingle(e => e.PropertyName == nameof(CriarTarefaRequest.Descricao));
    }

    [Fact(DisplayName = "Requisição mínima (só o título) é válida")]
    public void SomenteTitulo_EhValido()
    {
        _validator.Validate(new CriarTarefaRequest("Tarefa")).IsValid.Should().BeTrue();
    }
}
