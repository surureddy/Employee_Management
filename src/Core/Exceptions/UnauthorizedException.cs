namespace EmployeeManagement.Core.Exceptions;

/// <summary>
/// Exception thrown when authentication fails
/// </summary>
public class UnauthorizedException : EmployeeManagementException
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}

