using FluentValidation;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Validators;

internal static class RegrasTarefa
{
    /// <summary>RN07: título obrigatório, de 3 a 100 caracteres.</summary>
    public static IRuleBuilderOptions<T, string> TituloValido<T>(this IRuleBuilder<T, string> regra) =>
        regra.Must(t => !string.IsNullOrWhiteSpace(t)).WithMessage("O título é obrigatório.")
             .Must(t => t is null || t.Trim().Length is >= Tarefa.TituloTamanhoMinimo and <= Tarefa.TituloTamanhoMaximo)
             .WithMessage($"O título deve ter entre {Tarefa.TituloTamanhoMinimo} e {Tarefa.TituloTamanhoMaximo} caracteres.");

    /// <summary>RN07: descrição com no máximo 500 caracteres.</summary>
    public static IRuleBuilderOptions<T, string?> DescricaoValida<T>(this IRuleBuilder<T, string?> regra) =>
        regra.Must(d => d is null || d.Trim().Length <= Tarefa.DescricaoTamanhoMaximo)
             .WithMessage($"A descrição deve ter no máximo {Tarefa.DescricaoTamanhoMaximo} caracteres.");
}

public class CriarTarefaRequestValidator : AbstractValidator<CriarTarefaRequest>
{
    public CriarTarefaRequestValidator(IDataHora dataHora)
    {
        RuleFor(r => r.Titulo).TituloValido();
        RuleFor(r => r.Descricao).DescricaoValida();
        RuleFor(r => r.Prioridade).IsInEnum().WithMessage("Prioridade inválida. Use Baixa, Media ou Alta.");

        // RN09: na criação, o vencimento não pode ser anterior a hoje.
        RuleFor(r => r.DataVencimento)
            .Must(data => data is null || data.Value >= dataHora.Hoje)
            .WithMessage("A data de vencimento não pode ser anterior à data atual.");
    }
}

public class AtualizarTarefaRequestValidator : AbstractValidator<AtualizarTarefaRequest>
{
    public AtualizarTarefaRequestValidator()
    {
        RuleFor(r => r.Titulo).TituloValido();
        RuleFor(r => r.Descricao).DescricaoValida();
        RuleFor(r => r.Prioridade).IsInEnum().WithMessage("Prioridade inválida. Use Baixa, Media ou Alta.");
    }
}

public class AlterarStatusRequestValidator : AbstractValidator<AlterarStatusRequest>
{
    public AlterarStatusRequestValidator()
    {
        RuleFor(r => r.Status).IsInEnum().WithMessage("Status inválido. Use Pendente, EmAndamento ou Concluida.");
    }
}
