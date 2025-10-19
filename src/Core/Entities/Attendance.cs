using EmployeeManagement.Core.Enums;

namespace EmployeeManagement.Core.Entities;

/// <summary>
/// Represents an attendance record for an employee
/// </summary>
public class Attendance
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public DateTime? ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public decimal? HoursWorked { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
}

