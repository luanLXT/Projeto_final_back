using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Application.Services;

namespace TaskFlow.API.Controllers;

/// <summary>Categorias do usuário logado, para agrupar tarefas (RB10).</summary>
[ApiController]
[Route("api/categorias")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class CategoriasController(ICategoriaService categoriaService) : ControllerBase
{
    /// <summary>Lista as categorias em ordem alfabética, com a quantidade de tarefas de cada uma.</summary>
    /// <response code="200">Lista de categorias.</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoriaResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoriaResponse>>> Listar(CancellationToken ct) =>
        Ok(await categoriaService.ListarAsync(ct));

    /// <summary>Retorna uma categoria pelo id.</summary>
    /// <response code="200">Categoria encontrada.</response>
    /// <response code="404">Categoria inexistente ou de outro usuário.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<CategoriaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaResponse>> Obter(Guid id, CancellationToken ct) =>
        Ok(await categoriaService.ObterAsync(id, ct));

    /// <summary>Cria uma categoria.</summary>
    /// <response code="201">Categoria criada.</response>
    /// <response code="400">Nome inválido.</response>
    /// <response code="409">Já existe uma categoria com este nome (RN15).</response>
    [HttpPost]
    [ProducesResponseType<CategoriaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaResponse>> Criar(CategoriaRequest request, CancellationToken ct)
    {
        var categoria = await categoriaService.CriarAsync(request, ct);
        return CreatedAtAction(nameof(Obter), new { id = categoria.Id }, categoria);
    }

    /// <summary>Renomeia uma categoria.</summary>
    /// <response code="200">Categoria atualizada.</response>
    /// <response code="400">Nome inválido.</response>
    /// <response code="404">Categoria inexistente ou de outro usuário.</response>
    /// <response code="409">Já existe outra categoria com este nome (RN15).</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<CategoriaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaResponse>> Atualizar(Guid id, CategoriaRequest request, CancellationToken ct) =>
        Ok(await categoriaService.AtualizarAsync(id, request, ct));

    /// <summary>Exclui uma categoria sem tarefas.</summary>
    /// <response code="204">Categoria excluída.</response>
    /// <response code="404">Categoria inexistente ou de outro usuário.</response>
    /// <response code="409">A categoria tem tarefas e não pode ser excluída (RN15).</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        await categoriaService.ExcluirAsync(id, ct);
        return NoContent();
    }
}
