using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Dashboard;
using TaskFlow.Application.Services;

namespace TaskFlow.API.Controllers;

/// <summary>Painel de acompanhamento.</summary>
[ApiController]
[Route("api/dashboard")]
[Authorize]
[Produces("application/json")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    /// <summary>Total de tarefas por status e quantidade de atrasadas (RB11).</summary>
    /// <response code="200">Resumo das tarefas do usuário logado.</response>
    /// <response code="401">Token ausente, inválido ou expirado.</response>
    [HttpGet("resumo")]
    [ProducesResponseType<ResumoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ResumoResponse>> ObterResumo(CancellationToken ct) =>
        Ok(await dashboardService.ObterResumoAsync(ct));
}
