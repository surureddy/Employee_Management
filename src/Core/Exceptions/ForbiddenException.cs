namespace EmployeeManagement.Core.Exceptions;

/// <summary>
/// Exception thrown when user doesn't have permission for an operation
/// </summary>
public class ForbiddenException : EmployeeManagementException
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

