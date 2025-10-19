namespace EmployeeManagement.Application.DTOs.Attendance;

/// <summary>
/// DTO for manual attendance corrections by HR
/// </summary>
public class ManualAttendanceDto
{
    public long EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public DateTime? ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

