using GraphQL_Project.DTOs;

namespace GraphQL_Project.Services;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync(int skip, int take, CancellationToken ct);
    Task<IReadOnlyList<ProjectDto>> GetByEmployeeIdsAsync(IReadOnlyList<int> employeeIds, CancellationToken ct);
    Task<ProjectDto> GetByIdAsync(int id, CancellationToken ct);
    Task<ProjectDto> CreateAsync(ProjectInput input, CancellationToken ct);
    Task<ProjectDto> UpdateAsync(int id, ProjectUpdateInput changes, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
