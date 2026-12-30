using GraphQL_Project.DTOs;
using GraphQL_Project.Services;
using HotChocolate.Language;

// Query for reading and Mutation for changing data

namespace GraphQL_Project.GraphQL;

[ExtendObjectType(OperationType.Query)]
public class EmployeeQuery
{
    public Task<IReadOnlyList<EmployeeDto>> GetEmployees(
        IEmployeeService service, CancellationToken ct, int skip = 0, int take = 20)
        => service.GetAllAsync(skip, take, ct);

    public Task<EmployeeDto> GetEmployeeById(int id, IEmployeeService service, CancellationToken ct)
        => service.GetByIdAsync(id, ct);
}

[ExtendObjectType(OperationType.Mutation)]
public class EmployeeMutation
{
    public Task<EmployeeDto> CreateEmployee(EmployeeInput input, IEmployeeService service, CancellationToken ct)
        => service.CreateAsync(input, ct);

    public Task<EmployeeDto> UpdateEmployee(
        int id, EmployeeUpdateInput input, IEmployeeService service, CancellationToken ct)
        => service.UpdateAsync(id, input, ct);

    public Task<bool> DeleteEmployee(int id, IEmployeeService service, CancellationToken ct)
        => service.DeleteAsync(id, ct);
}
