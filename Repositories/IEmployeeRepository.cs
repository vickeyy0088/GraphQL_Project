using GraphQL_Project.Models;

namespace GraphQL_Project.Repositories;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> GetAllAsync(int skip, int take, CancellationToken ct);
    Task<Employee?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, int? excludedId, CancellationToken ct);
    Task AddAsync(Employee employee, CancellationToken ct);
    Task UpdateAsync(Employee employee, CancellationToken ct);
    Task DeleteAsync(Employee employee, CancellationToken ct);
}
