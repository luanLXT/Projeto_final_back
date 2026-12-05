using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Domain.Entities;

/// <summary>Uma tarefa do usuário. Concentra as regras do ciclo de vida (RN07 a RN13).</summary>
public class Tarefa
{
    public const int TituloTamanhoMinimo = 3;
    public const int TituloTamanhoMaximo = 100;
    public const int DescricaoTamanhoMaximo = 500;

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid? CategoriaId { get; private set; }
    public Categoria? Categoria { get; private set; }

    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public Prioridade Prioridade { get; private set; }
    public StatusTarefa Status { get; private set; }
    public DateOnly? DataVencimento { get; private set; }

    public DateTime CriadaEmUtc { get; private set; }
    public DateTime AtualizadaEmUtc { get; private set; }

    /// <summary>RN11: preenchida quando a tarefa é concluída.</summary>
    public DateTime? ConcluidaEmUtc { get; private set; }

    private Tarefa() { } // usado pelo EF Core

    /// <summary>
    /// Cria uma tarefa nova. RN08: começa Pendente e, sem prioridade informada, é Média.
    /// RN09: o vencimento não pode ser anterior a hoje.
    /// "hoje" vem de fora porque depende do fuso horário do usuário, não do UTC.
    /// </summary>
    public Tarefa(
        Guid usuarioId,
        string titulo,
        string? descricao,
        Prioridade? prioridade,
        DateOnly? dataVencimento,
        Guid? categoriaId,
        DateTime agoraUtc,
        DateOnly hoje)
    {
        GarantirVencimentoNaoNoPassado(dataVencimento, hoje);

        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        DefinirDados(titulo, descricao, dataVencimento);
        Prioridade = prioridade ?? Prioridade.Media;
        CategoriaId = categoriaId;
        Status = StatusTarefa.Pendente;
        CriadaEmUtc = agoraUtc;
        AtualizadaEmUtc = agoraUtc;
    }

    /// <summary>RN12: atrasada quando o vencimento já passou e a tarefa não foi concluída.</summary>
    public bool IsAtrasada(DateOnly hoje) =>
        Status != StatusTarefa.Concluida
        && DataVencimento.HasValue
        && DataVencimento.Value < hoje;

    /// <summary>RN13: tarefa concluída não pode ser editada antes de ser reaberta.</summary>
    public void Editar(
        string titulo,
        string? descricao,
        Prioridade prioridade,
        DateOnly? dataVencimento,
        Guid? categoriaId,
        DateTime agoraUtc)
    {
        if (Status == StatusTarefa.Concluida)
            throw new BusinessRuleException("Tarefa concluída não pode ser editada. Reabra a tarefa antes de alterá-la.");

        DefinirDados(titulo, descricao, dataVencimento);
        Prioridade = prioridade;
        CategoriaId = categoriaId;
        AtualizadaEmUtc = agoraUtc;
    }

    /// <summary>
    /// RN10: só são permitidas as mudanças Pendente → Em andamento → Concluída
    /// e Concluída → Pendente (reabrir).
    /// </summary>
    public void AlterarStatus(StatusTarefa novoStatus, DateTime agoraUtc)
    {
        switch (Status, novoStatus)
        {
            case (StatusTarefa.Pendente, StatusTarefa.EmAndamento):
                Iniciar(agoraUtc);
                break;
            case (StatusTarefa.EmAndamento, StatusTarefa.Concluida):
                Concluir(agoraUtc);
                break;
            case (StatusTarefa.Concluida, StatusTarefa.Pendente):
                Reabrir(agoraUtc);
                break;
            default:
                throw new BusinessRuleException(
                    $"Mudança de status inválida: {Status} → {novoStatus}. " +
                    "A ordem é Pendente → EmAndamento → Concluida, e uma tarefa concluída só pode voltar para Pendente.");
        }
    }

    private void Iniciar(DateTime agoraUtc)
    {
        Status = StatusTarefa.EmAndamento;
        AtualizadaEmUtc = agoraUtc;
    }

    /// <summary>RN11: registra a data e a hora da conclusão.</summary>
    private void Concluir(DateTime agoraUtc)
    {
        Status = StatusTarefa.Concluida;
        ConcluidaEmUtc = agoraUtc;
        AtualizadaEmUtc = agoraUtc;
    }

    private void Reabrir(DateTime agoraUtc)
    {
        Status = StatusTarefa.Pendente;
        ConcluidaEmUtc = null;
        AtualizadaEmUtc = agoraUtc;
    }

    /// <summary>RN07: título obrigatório de 3 a 100 caracteres; descrição até 500.</summary>
    private void DefinirDados(string titulo, string? descricao, DateOnly? dataVencimento)
    {
        var tituloLimpo = (titulo ?? string.Empty).Trim();
        if (tituloLimpo.Length is < TituloTamanhoMinimo or > TituloTamanhoMaximo)
            throw new BusinessRuleException(
                $"O título deve ter entre {TituloTamanhoMinimo} e {TituloTamanhoMaximo} caracteres.");

        var descricaoLimpa = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        if (descricaoLimpa?.Length > DescricaoTamanhoMaximo)
            throw new BusinessRuleException(
                $"A descrição deve ter no máximo {DescricaoTamanhoMaximo} caracteres.");

        Titulo = tituloLimpo;
        Descricao = descricaoLimpa;
        DataVencimento = dataVencimento;
    }

    private static void GarantirVencimentoNaoNoPassado(DateOnly? dataVencimento, DateOnly hoje)
    {
        if (dataVencimento.HasValue && dataVencimento.Value < hoje)
            throw new BusinessRuleException("A data de vencimento não pode ser anterior à data atual.");
    }
}
