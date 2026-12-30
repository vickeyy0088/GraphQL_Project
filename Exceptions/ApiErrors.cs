using HotChocolate;
using HotChocolate.Execution;

namespace GraphQL_Project.Exceptions;

public class ApiException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

public static class ApiErrors
{
    public static ApiException InvalidInput(string message) =>
        new("INVALID_INPUT", message);

    public static ApiException EmployeeNotFound(int id) =>
        new("EMPLOYEE_NOT_FOUND", $"Employee {id} was not found.");

    public static ApiException DuplicateEmail() =>
        new("DUPLICATE_EMAIL", "An employee with this email already exists.");

    public static ApiException EmployeeHasProjects(int id) =>
        new("EMPLOYEE_HAS_PROJECTS", $"Employee {id} still has projects. Move or delete them first.");

    public static ApiException ProjectNotFound(int id) =>
        new("PROJECT_NOT_FOUND", $"Project {id} was not found.");
}

public class ApiErrorFilter : IErrorFilter
{
    public IError OnError(IError error) =>
        error.Exception is ApiException exception
            ? ErrorBuilder.FromError(error)
                .SetMessage(exception.Message)
                .SetCode(exception.Code)
                .SetException(null)
                .Build()
            : error;
}
