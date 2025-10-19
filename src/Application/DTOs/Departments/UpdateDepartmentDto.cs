namespace EmployeeManagement.Application.DTOs.Departments;

/// <summary>
/// DTO for updating a department
/// </summary>
public class UpdateDepartmentDto
{
    public string Name { get; set; } = string.Empty;
    public long? ManagerId { get; set; }
}

