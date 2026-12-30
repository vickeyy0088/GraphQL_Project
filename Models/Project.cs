namespace GraphQL_Project.Models;

public class Project
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int EmployeeId { get; set; }
}

// not have navigation properties
// The link is only the number EmployeeId, 
// and projects are loaded by the DataLoader in GraphQL/. 
// This keeps the models simple.
