namespace TaskFlow.Application.Interfaces;

/// <summary>Confirma no banco, de uma vez, todas as alterações feitas pelos repositórios.</summary>
public interface IUnitOfWork
{
    Task SalvarAlteracoesAsync(CancellationToken ct = default);
}
