using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Attendance entity
/// </summary>
public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Attendance?> GetByEmployeeAndDateAsync(long employeeId, DateTime date, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date.Date == date.Date, cancellationToken);
    }

    public async Task<(IEnumerable<Attendance> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        long? employeeId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Include(a => a.Employee).AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(a => a.EmployeeId == employeeId.Value);

        if (from.HasValue)
            query = query.Where(a => a.Date >= from.Value.Date);

        if (to.HasValue)
            query = query.Where(a => a.Date <= to.Value.Date);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IEnumerable<Attendance>> GetByEmployeeAndDateRangeAsync(
        long employeeId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(a => a.Employee)
            .Where(a => a.EmployeeId == employeeId && a.Date >= from.Date && a.Date <= to.Date)
            .OrderBy(a => a.Date)
            .ToListAsync(cancellationToken);
    }
}

