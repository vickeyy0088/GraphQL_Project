using System.ComponentModel.DataAnnotations;

namespace GraphQL_Project.DTOs;

public record EmployeeDto(int Id, string Name, string Email, string PhoneNumber, string City);

public record EmployeeUpdateInput
{
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? City { get; init; }
}

public record EmployeeInput
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    [Required, Phone, StringLength(20)]
    public required string PhoneNumber { get; init; }

    [Required, StringLength(100)]
    public required string City { get; init; }
}
