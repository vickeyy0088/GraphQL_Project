using GraphQL_Project.DTOs;

namespace GraphQL_Project.GraphQL;

[ExtendObjectType<EmployeeDto>]
public class EmployeeProjectsResolver
{
    public async Task<IReadOnlyList<ProjectDto>> GetProjects(
        [Parent] EmployeeDto employee, ProjectsByEmployeeDataLoader loader, CancellationToken ct)
        => await loader.LoadAsync(employee.Id, ct) ?? [];
}

/*
LoadAsync(id) doesn't query the database. It notes the id and returns a pending task.
When the resolvers are all waiting, it calls LoadBatchAsync with every id collected.
The repository runs one query, in effect:

SELECT * FROM Projects WHERE EmployeeId IN (1, 2, 3)
*/