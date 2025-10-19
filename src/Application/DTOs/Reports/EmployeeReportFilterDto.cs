namespace EmployeeManagement.Application.DTOs.Reports;

/// <summary>
/// DTO for filtering employee reports
/// </summary>
public class EmployeeReportFilterDto
{
    public int? DepartmentId { get; set; }
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
}

