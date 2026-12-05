namespace TaskFlow.Application.DTOs.Dashboard;

/// <summary>Resumo do painel: quantidade de tarefas por status e de atrasadas (RB11).</summary>
public record ResumoResponse(int Total, int Pendentes, int EmAndamento, int Concluidas, int Atrasadas);
