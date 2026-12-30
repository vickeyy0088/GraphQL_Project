using GraphQL_Project.DTOs;
using GraphQL_Project.Services;
using HotChocolate.Language;

namespace GraphQL_Project.GraphQL;

[ExtendObjectType(OperationType.Query)]
public class ProjectQuery
{
    public Task<IReadOnlyList<ProjectDto>> GetProjects(
        IProjectService service, CancellationToken ct, int skip = 0, int take = 20)
        => service.GetAllAsync(skip, take, ct);

    public Task<ProjectDto> GetProjectById(int id, IProjectService service, CancellationToken ct)
        => service.GetByIdAsync(id, ct);
}

[ExtendObjectType(OperationType.Mutation)]
public class ProjectMutation
{
    public Task<ProjectDto> CreateProject(ProjectInput input, IProjectService service, CancellationToken ct)
        => service.CreateAsync(input, ct);

    public Task<ProjectDto> UpdateProject(
        int id, ProjectUpdateInput input, IProjectService service, CancellationToken ct)
        => service.UpdateAsync(id, input, ct);

    public Task<bool> DeleteProject(int id, IProjectService service, CancellationToken ct)
        => service.DeleteAsync(id, ct);
}
