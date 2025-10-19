using EmployeeManagement.Application.DTOs.Reports;

namespace EmployeeManagement.Application.Contracts;

/// <summary>
/// Service interface for generating reports in various formats
/// </summary>
public interface IReportService
{
    Task<byte[]> GenerateEmployeeDirectoryPdfAsync(EmployeeReportFilterDto filter, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateEmployeeDirectoryExcelAsync(EmployeeReportFilterDto filter, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateAttendanceReportPdfAsync(AttendanceReportFilterDto filter, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateAttendanceReportExcelAsync(AttendanceReportFilterDto filter, CancellationToken cancellationToken = default);
    Task<byte[]> GenerateSalaryReportExcelAsync(SalaryReportFilterDto filter, CancellationToken cancellationToken = default);
}

