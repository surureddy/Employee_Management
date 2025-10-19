namespace EmployeeManagement.Application.DTOs.Salaries;

/// <summary>
/// DTO for generating salary for a specific month
/// </summary>
public class GenerateSalaryDto
{
    public string Month { get; set; } = string.Empty; // Format: YYYY-MM
    public List<long>? EmployeeIds { get; set; } // Null = all active employees
}

