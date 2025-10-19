namespace EmployeeManagement.Application.DTOs.Attendance;

/// <summary>
/// DTO for attendance record
/// </summary>
public class AttendanceDto
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime Date { get; set; }
    public DateTime? ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public decimal? HoursWorked { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

