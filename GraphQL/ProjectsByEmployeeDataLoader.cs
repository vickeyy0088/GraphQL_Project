using GraphQL_Project.DTOs;
using GraphQL_Project.Services;
using GreenDonut;

namespace GraphQL_Project.GraphQL;

public class ProjectsByEmployeeDataLoader(
    IServiceScopeFactory scopeFactory,
    IBatchScheduler scheduler,
    DataLoaderOptions options)
    : BatchDataLoader<int, ProjectDto[]>(scheduler, options)
{
    protected override async Task<IReadOnlyDictionary<int, ProjectDto[]>> LoadBatchAsync(
        IReadOnlyList<int> keys, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IProjectService>();

        var projects = await service.GetByEmployeeIdsAsync(keys, cancellationToken);

        return projects
            .GroupBy(p => p.EmployeeId)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}

/*

Postman
  │
Hot Chocolate reads the query
  │
  ├─ 1. employees ──► EmployeeQuery.GetEmployees
  │                    └► service ► repository ► DB (query 1: employees 1, 2, 3)
  │
  ├─ 2. projects, once per employee ──► EmployeeProjectsResolver
  │        employee 1 ► loader.LoadAsync(1)  (waits)
  │        employee 2 ► loader.LoadAsync(2)  (waits)
  │        employee 3 ► loader.LoadAsync(3)  (waits)
  │
  ├─ 3. DataLoader runs LoadBatchAsync([1, 2, 3]) once
  │        └► service ► repository ► DB (query 2: all their projects)
  │
  └─ 4. each resolver gets its own list ► JSON response
  
*/
