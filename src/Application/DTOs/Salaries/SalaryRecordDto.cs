namespace EmployeeManagement.Application.DTOs.Salaries;

/// <summary>
/// DTO for salary record
/// </summary>
public class SalaryRecordDto
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public string Month { get; set; } = string.Empty;
    public decimal Basic { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetPay { get; set; }
    public DateTime? PaidOn { get; set; }
}

