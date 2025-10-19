namespace EmployeeManagement.Application.DTOs.Employees;

/// <summary>
/// DTO for bulk employee operations
/// </summary>
public class BulkEmployeeOperationDto
{
    public List<BulkEmployeeItemDto> Employees { get; set; } = new();
}

public class BulkEmployeeItemDto
{
    public long? Id { get; set; } // Null for create
    public string Action { get; set; } = string.Empty; // "create", "update", "delete"
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public DateTime? DateOfJoining { get; set; }
    public decimal? Salary { get; set; }
    public string? Address { get; set; }
}

public class BulkOperationResultDto
{
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<BulkOperationErrorDto> Errors { get; set; } = new();
}

public class BulkOperationErrorDto
{
    public int RowIndex { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
}

