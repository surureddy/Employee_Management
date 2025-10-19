namespace EmployeeManagement.Application.DTOs.Reports;

/// <summary>
/// DTO for filtering salary reports
/// </summary>
public class SalaryReportFilterDto
{
    public long? EmployeeId { get; set; }
    public string? Month { get; set; }
}

