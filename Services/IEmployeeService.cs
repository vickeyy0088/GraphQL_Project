using GraphQL_Project.DTOs;

namespace GraphQL_Project.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync(int skip, int take, CancellationToken ct);
    Task<EmployeeDto> GetByIdAsync(int id, CancellationToken ct);
    Task<EmployeeDto> CreateAsync(EmployeeInput input, CancellationToken ct);
    Task<EmployeeDto> UpdateAsync(int id, EmployeeUpdateInput changes, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
