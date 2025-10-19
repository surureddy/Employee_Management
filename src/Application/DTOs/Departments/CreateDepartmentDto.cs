namespace EmployeeManagement.Application.DTOs.Departments;

/// <summary>
/// DTO for creating a department
/// </summary>
public class CreateDepartmentDto
{
    public string Name { get; set; } = string.Empty;
    public long? ManagerId { get; set; }
}

