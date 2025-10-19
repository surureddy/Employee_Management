using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Application.Contracts;

/// <summary>
/// Repository interface for Attendance-specific operations
/// </summary>
public interface IAttendanceRepository : IRepository<Attendance>
{
    Task<Attendance?> GetByEmployeeAndDateAsync(long employeeId, DateTime date, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Attendance> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        long? employeeId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Attendance>> GetByEmployeeAndDateRangeAsync(
        long employeeId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);
}

