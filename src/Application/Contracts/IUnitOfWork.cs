using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Application.Contracts;

/// <summary>
/// Unit of Work interface for managing transactions across repositories
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Department> Departments { get; }
    IEmployeeRepository Employees { get; }
    IAttendanceRepository Attendance { get; }
    IRepository<SalaryRecord> SalaryRecords { get; }
    IRepository<AuditLog> AuditLogs { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}

