using System.ComponentModel.DataAnnotations;
using GraphQL_Project.Exceptions;
using GraphQL_Project.Models;

namespace GraphQL_Project.DTOs;

public static class EmployeeMappings
{
    // validateAllProperties: true checks all rules, not only [Required].
    public static void Validate(this EmployeeInput input)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(input, new ValidationContext(input), results, validateAllProperties: true))
            throw ApiErrors.InvalidInput(string.Join(" ", results.Select(r => r.ErrorMessage)));
    }

    // Database object → output.
    public static EmployeeDto ToDto(this Employee employee) =>
        new(employee.Id, employee.Name, employee.Email, employee.PhoneNumber, employee.City);

    // Create input → new Employee. Id is left as 0; the database assigns it.
    public static Employee ToEmployee(this EmployeeInput input) => new()
    {
        Name = input.Name,
        Email = input.Email,
        PhoneNumber = input.PhoneNumber,
        City = input.City
    };

    // It returns a full EmployeeInput
    public static EmployeeInput MergeWith(this EmployeeUpdateInput changes, Employee current) => new()
    {
        Name = changes.Name ?? current.Name,
        Email = changes.Email ?? current.Email,
        PhoneNumber = changes.PhoneNumber ?? current.PhoneNumber,
        City = changes.City ?? current.City
    };

    // Copies the values onto the existing employee. Id stays the same
    public static void ApplyTo(this EmployeeInput input, Employee employee)
    {
        employee.Name = input.Name;
        employee.Email = input.Email;
        employee.PhoneNumber = input.PhoneNumber;
        employee.City = input.City;
    }
}
