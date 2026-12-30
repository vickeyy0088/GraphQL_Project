using System.ComponentModel.DataAnnotations;

namespace GraphQL_Project.DTOs;

public record ProjectDto(int Id, string Name, string? Description, int EmployeeId);

public record ProjectUpdateInput
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public int? EmployeeId { get; init; }
}

public record ProjectInput
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [StringLength(500)]
    public string? Description { get; init; }

    public required int EmployeeId { get; init; }
}
