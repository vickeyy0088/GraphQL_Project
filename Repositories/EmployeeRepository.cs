using GraphQL_Project.Data;
using GraphQL_Project.Exceptions;
using GraphQL_Project.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GraphQL_Project.Repositories;

public class EmployeeRepository(AppDbContext db) : IEmployeeRepository
{
    public async Task<IReadOnlyList<Employee>> GetAllAsync(int skip, int take, CancellationToken ct) =>
        await db.Employees.AsNoTracking().OrderBy(e => e.Id).Skip(skip).Take(take).ToListAsync(ct);

    public Task<Employee?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<bool> EmailExistsAsync(string email, int? excludedId, CancellationToken ct) =>
        db.Employees.AnyAsync(e => e.Email == email && e.Id != excludedId, ct);

    public Task AddAsync(Employee employee, CancellationToken ct)
    {
        db.Employees.Add(employee);
        return SaveAsync(ct);
    }

    public Task UpdateAsync(Employee employee, CancellationToken ct)
    {
        db.Employees.Update(employee);
        return SaveAsync(ct);
    }

    public Task DeleteAsync(Employee employee, CancellationToken ct)
    {
        db.Employees.Remove(employee);
        return SaveDeleteAsync(employee.Id, ct);
    }

    private async Task SaveDeleteAsync(int id, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            throw ApiErrors.EmployeeHasProjects(id);
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }

    private async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw ApiErrors.DuplicateEmail();
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }
}
