using GraphQL_Project.Models;

namespace GraphQL_Project.Repositories;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> GetAllAsync(int skip, int take, CancellationToken ct);
    Task<IReadOnlyList<Project>> GetByEmployeeIdsAsync(IReadOnlyList<int> employeeIds, CancellationToken ct);
    Task<Project?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> AnyForEmployeeAsync(int employeeId, CancellationToken ct);
    Task AddAsync(Project project, CancellationToken ct);
    Task UpdateAsync(Project project, CancellationToken ct);
    Task DeleteAsync(Project project, CancellationToken ct);
}
