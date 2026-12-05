using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Persistence.Seed;

/// <summary>
/// Cria um usuário de demonstração com categorias e tarefas para a apresentação.
/// Só roda se o usuário de demonstração ainda não existir.
/// </summary>
public class DadosDemonstracao(
    TaskFlowDbContext db,
    IPasswordHasher passwordHasher,
    IDataHora dataHora,
    ILogger<DadosDemonstracao> logger)
{
    public const string EmailDemo = "demo@taskflow.com";
    public const string SenhaDemo = "Demo1234";

    public async Task CriarAsync(CancellationToken ct = default)
    {
        if (await db.Usuarios.AnyAsync(u => u.Email == EmailDemo, ct))
            return;

        var agora = dataHora.AgoraUtc;
        var hoje = dataHora.Hoje;

        var usuario = new Usuario("Usuário Demo", EmailDemo, passwordHasher.GerarHash(SenhaDemo), agora);
        var faculdade = new Categoria(usuario.Id, "Faculdade", agora);
        var trabalho = new Categoria(usuario.Id, "Trabalho", agora);
        var pessoal = new Categoria(usuario.Id, "Pessoal", agora);

        var tarefas = new List<Tarefa>
        {
            new(usuario.Id, "Entregar o Projeto Final", "API, front-end, testes e README.",
                Prioridade.Alta, hoje.AddDays(7), faculdade.Id, agora, hoje),
            new(usuario.Id, "Estudar para a prova de Banco de Dados", "Normalização e SQL.",
                Prioridade.Alta, hoje.AddDays(3), faculdade.Id, agora, hoje),
            new(usuario.Id, "Montar slides da apresentação", null,
                Prioridade.Media, hoje.AddDays(5), faculdade.Id, agora, hoje),
            new(usuario.Id, "Enviar relatório semanal", "Resumo das entregas da semana.",
                Prioridade.Media, hoje.AddDays(1), trabalho.Id, agora, hoje),
            new(usuario.Id, "Comprar presente de aniversário", null,
                Prioridade.Baixa, null, pessoal.Id, agora, hoje),
            CriarTarefaAtrasada(usuario.Id, trabalho.Id, agora, hoje),
        };

        // Variedade de status para o painel ficar interessante.
        tarefas[1].AlterarStatus(StatusTarefa.EmAndamento, agora);
        tarefas[3].AlterarStatus(StatusTarefa.EmAndamento, agora);
        tarefas[3].AlterarStatus(StatusTarefa.Concluida, agora);

        db.Usuarios.Add(usuario);
        db.Categorias.AddRange(faculdade, trabalho, pessoal);
        db.Tarefas.AddRange(tarefas);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Dados de demonstração criados para {Email}.", EmailDemo);
    }

    /// <summary>
    /// Simula uma tarefa criada 10 dias atrás, com prazo de 3 dias atrás: hoje ela está atrasada (RN12).
    /// </summary>
    private static Tarefa CriarTarefaAtrasada(Guid usuarioId, Guid categoriaId, DateTime agora, DateOnly hoje) =>
        new(usuarioId, "Atualizar planilha de horas", "Lançar as horas do mês passado.",
            Prioridade.Alta, hoje.AddDays(-3), categoriaId, agora.AddDays(-10), hoje.AddDays(-10));
}
