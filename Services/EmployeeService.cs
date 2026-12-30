using GraphQL_Project.DTOs;
using GraphQL_Project.Exceptions;
using GraphQL_Project.Models;
using GraphQL_Project.Repositories;

namespace GraphQL_Project.Services;

public class EmployeeService(IEmployeeRepository repository, IProjectRepository projects) : IEmployeeService
{
    private const int MaxPageSize = 100;

    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(int skip, int take, CancellationToken ct)
    {
        var employees = await repository.GetAllAsync(Math.Max(skip, 0), Math.Clamp(take, 1, MaxPageSize), ct);
        return employees.Select(e => e.ToDto()).ToList();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id, CancellationToken ct) =>
        (await FindAsync(id, ct)).ToDto();

    public async Task<EmployeeDto> CreateAsync(EmployeeInput input, CancellationToken ct)
    {
        input.Validate();
        await EnsureEmailIsFreeAsync(input.Email, null, ct);

        var employee = input.ToEmployee();
        await repository.AddAsync(employee, ct);
        return employee.ToDto();
    }

    public async Task<EmployeeDto> UpdateAsync(int id, EmployeeUpdateInput changes, CancellationToken ct)
    {
        var employee = await FindAsync(id, ct);
        var input = changes.MergeWith(employee);
        input.Validate();
        await EnsureEmailIsFreeAsync(input.Email, id, ct);

        input.ApplyTo(employee);
        await repository.UpdateAsync(employee, ct);
        return employee.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var employee = await FindAsync(id, ct);

        if (await projects.AnyForEmployeeAsync(id, ct))
            throw ApiErrors.EmployeeHasProjects(id);

        await repository.DeleteAsync(employee, ct);
        return true;
    }

    private async Task<Employee> FindAsync(int id, CancellationToken ct) =>
        await repository.GetByIdAsync(id, ct) ?? throw ApiErrors.EmployeeNotFound(id);

    private async Task EnsureEmailIsFreeAsync(string email, int? excludedId, CancellationToken ct)
    {
        if (await repository.EmailExistsAsync(email, excludedId, ct))
            throw ApiErrors.DuplicateEmail();
    }
}
