using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Application.Services;

namespace TaskFlow.API.Controllers;

/// <summary>Tarefas do usuário logado. Tarefas de outros usuários respondem 404 (RN06).</summary>
[ApiController]
[Route("api/tarefas")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class TarefasController(ITarefaService tarefaService) : ControllerBase
{
    /// <summary>Lista as tarefas, com filtros e ordenação opcionais (RB07).</summary>
    /// <remarks>
    /// Exemplos:
    /// - `GET /api/tarefas?status=Pendente&amp;ordenarPor=Prioridade&amp;direcao=Desc`
    /// - `GET /api/tarefas?atrasadas=true`
    /// </remarks>
    /// <response code="200">Lista de tarefas (pode ser vazia).</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TarefaResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TarefaResponse>>> Listar([FromQuery] TarefaFiltro filtro, CancellationToken ct) =>
        Ok(await tarefaService.ListarAsync(filtro, ct));

    /// <summary>Retorna uma tarefa pelo id.</summary>
    /// <response code="200">Tarefa encontrada.</response>
    /// <response code="404">Tarefa inexistente ou de outro usuário.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<TarefaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> Obter(Guid id, CancellationToken ct) =>
        Ok(await tarefaService.ObterAsync(id, ct));

    /// <summary>Cria uma tarefa (RB03).</summary>
    /// <remarks>Toda tarefa nasce Pendente; sem prioridade informada, ela é Media (RN08).</remarks>
    /// <response code="201">Tarefa criada.</response>
    /// <response code="400">Dados inválidos (ex.: título curto ou vencimento no passado).</response>
    /// <response code="404">Categoria informada não existe.</response>
    [HttpPost]
    [ProducesResponseType<TarefaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> Criar(CriarTarefaRequest request, CancellationToken ct)
    {
        var tarefa = await tarefaService.CriarAsync(request, ct);
        return CreatedAtAction(nameof(Obter), new { id = tarefa.Id }, tarefa);
    }

    /// <summary>Edita título, descrição, prioridade, vencimento e categoria (RB04).</summary>
    /// <remarks>Tarefas concluídas não podem ser editadas; reabra antes (RN13).</remarks>
    /// <response code="200">Tarefa atualizada.</response>
    /// <response code="400">Dados inválidos ou tarefa concluída.</response>
    /// <response code="404">Tarefa ou categoria inexistente.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<TarefaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> Atualizar(Guid id, AtualizarTarefaRequest request, CancellationToken ct) =>
        Ok(await tarefaService.AtualizarAsync(id, request, ct));

    /// <summary>Muda o status da tarefa (RB05).</summary>
    /// <remarks>
    /// Ordem permitida: Pendente → EmAndamento → Concluida. Uma tarefa Concluida pode voltar a Pendente (RN10).
    /// Ao concluir, a data e a hora da conclusão são registradas (RN11).
    /// </remarks>
    /// <response code="200">Status alterado.</response>
    /// <response code="400">Mudança de status não permitida.</response>
    /// <response code="404">Tarefa inexistente ou de outro usuário.</response>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType<TarefaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TarefaResponse>> AlterarStatus(Guid id, AlterarStatusRequest request, CancellationToken ct) =>
        Ok(await tarefaService.AlterarStatusAsync(id, request, ct));

    /// <summary>Exclui a tarefa definitivamente (RN14).</summary>
    /// <response code="204">Tarefa excluída.</response>
    /// <response code="404">Tarefa inexistente ou de outro usuário.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        await tarefaService.ExcluirAsync(id, ct);
        return NoContent();
    }
}
