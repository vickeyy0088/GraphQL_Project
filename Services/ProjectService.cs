using GraphQL_Project.DTOs;
using GraphQL_Project.Exceptions;
using GraphQL_Project.Models;
using GraphQL_Project.Repositories;

namespace GraphQL_Project.Services;

public class ProjectService(IProjectRepository repository, IEmployeeRepository employees) : IProjectService
{
    private const int MaxPageSize = 100;

    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync(int skip, int take, CancellationToken ct)
    {
        var projects = await repository.GetAllAsync(Math.Max(skip, 0), Math.Clamp(take, 1, MaxPageSize), ct);
        return projects.Select(p => p.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ProjectDto>> GetByEmployeeIdsAsync(
        IReadOnlyList<int> employeeIds, CancellationToken ct)
    {
        var projects = await repository.GetByEmployeeIdsAsync(employeeIds, ct);
        return projects.Select(p => p.ToDto()).ToList();
    }

    public async Task<ProjectDto> GetByIdAsync(int id, CancellationToken ct) =>
        (await FindAsync(id, ct)).ToDto();

    public async Task<ProjectDto> CreateAsync(ProjectInput input, CancellationToken ct)
    {
        input.Validate();
        await EnsureEmployeeExistsAsync(input.EmployeeId, ct);

        var project = input.ToProject();
        await repository.AddAsync(project, ct);
        return project.ToDto();
    }

    public async Task<ProjectDto> UpdateAsync(int id, ProjectUpdateInput changes, CancellationToken ct)
    {
        var project = await FindAsync(id, ct);
        var input = changes.MergeWith(project);
        input.Validate();
        await EnsureEmployeeExistsAsync(input.EmployeeId, ct);

        input.ApplyTo(project);
        await repository.UpdateAsync(project, ct);
        return project.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        await repository.DeleteAsync(await FindAsync(id, ct), ct);
        return true;
    }

    private async Task<Project> FindAsync(int id, CancellationToken ct) =>
        await repository.GetByIdAsync(id, ct) ?? throw ApiErrors.ProjectNotFound(id);

    private async Task EnsureEmployeeExistsAsync(int employeeId, CancellationToken ct)
    {
        if (await employees.GetByIdAsync(employeeId, ct) is null)
            throw ApiErrors.EmployeeNotFound(employeeId);
    }
}
