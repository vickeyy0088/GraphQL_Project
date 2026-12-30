using GraphQL_Project.Data;
using GraphQL_Project.Exceptions;
using GraphQL_Project.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GraphQL_Project.Repositories;

public class ProjectRepository(AppDbContext db) : IProjectRepository
{
    public async Task<IReadOnlyList<Project>> GetAllAsync(int skip, int take, CancellationToken ct) =>
        await db.Projects.AsNoTracking().OrderBy(p => p.Id).Skip(skip).Take(take).ToListAsync(ct);

    public async Task<IReadOnlyList<Project>> GetByEmployeeIdsAsync(
        IReadOnlyList<int> employeeIds, CancellationToken ct) =>
        await db.Projects.AsNoTracking()
            .Where(p => employeeIds.Contains(p.EmployeeId))
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

    public Task<Project?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> AnyForEmployeeAsync(int employeeId, CancellationToken ct) =>
        db.Projects.AnyAsync(p => p.EmployeeId == employeeId, ct);

    public Task AddAsync(Project project, CancellationToken ct)
    {
        db.Projects.Add(project);
        return SaveAsync(project.EmployeeId, ct);
    }

    public Task UpdateAsync(Project project, CancellationToken ct)
    {
        db.Projects.Update(project);
        return SaveAsync(project.EmployeeId, ct);
    }

    public async Task DeleteAsync(Project project, CancellationToken ct)
    {
        db.Projects.Remove(project);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }

    private async Task SaveAsync(int employeeId, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            throw ApiErrors.EmployeeNotFound(employeeId);
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }
}
