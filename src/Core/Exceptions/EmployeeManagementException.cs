namespace EmployeeManagement.Core.Exceptions;

/// <summary>
/// Base exception class for all employee management domain exceptions
/// </summary>
public abstract class EmployeeManagementException : Exception
{
    protected EmployeeManagementException(string message) : base(message)
    {
    }

    protected EmployeeManagementException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}

