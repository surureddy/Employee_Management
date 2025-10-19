namespace EmployeeManagement.Application.DTOs.Reports;

/// <summary>
/// DTO for filtering attendance reports
/// </summary>
public class AttendanceReportFilterDto
{
    public long? EmployeeId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

