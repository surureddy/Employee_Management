namespace EmployeeManagement.Application.DTOs.Employees;

/// <summary>
/// DTO for updating an employee
/// </summary>
public class UpdateEmployeeDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public DateTime DateOfJoining { get; set; }
    public decimal Salary { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}

