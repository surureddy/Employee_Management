namespace EmployeeManagement.Core.Entities;

/// <summary>
/// Represents a salary record for an employee for a specific month
/// </summary>
public class SalaryRecord
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public string Month { get; set; } = string.Empty; // Format: YYYY-MM
    public decimal Basic { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetPay { get; set; }
    public DateTime? PaidOn { get; set; }
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
}

