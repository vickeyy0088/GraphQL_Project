using System.ComponentModel.DataAnnotations;
using GraphQL_Project.Exceptions;
using GraphQL_Project.Models;

namespace GraphQL_Project.DTOs;

public static class ProjectMappings
{
    public static void Validate(this ProjectInput input)
    {
        var results = new List<ValidationResult>();

        if (!Validator.TryValidateObject(input, new ValidationContext(input), results, validateAllProperties: true))
            throw ApiErrors.InvalidInput(string.Join(" ", results.Select(r => r.ErrorMessage)));
    }

    public static ProjectDto ToDto(this Project project) =>
        new(project.Id, project.Name, project.Description, project.EmployeeId);

    public static Project ToProject(this ProjectInput input) => new()
    {
        Name = input.Name,
        Description = input.Description,
        EmployeeId = input.EmployeeId
    };

    public static ProjectInput MergeWith(this ProjectUpdateInput changes, Project current)
    {
        var description = changes.Description ?? current.Description;

        return new()
        {
            Name = changes.Name ?? current.Name,
            Description = string.IsNullOrWhiteSpace(description) ? null : description,
            EmployeeId = changes.EmployeeId ?? current.EmployeeId
        };
    }

    public static void ApplyTo(this ProjectInput input, Project project)
    {
        project.Name = input.Name;
        project.Description = input.Description;
        project.EmployeeId = input.EmployeeId;
    }
}
