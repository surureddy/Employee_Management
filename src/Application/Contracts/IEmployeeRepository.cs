using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Application.Contracts;

/// <summary>
/// Repository interface for Employee-specific operations
/// </summary>
public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByEmployeeCodeAsync(string employeeCode, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Employee> Items, int TotalCount)> GetPagedAsync(
        int page, 
        int pageSize, 
        int? departmentId = null, 
        string? search = null,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
}

