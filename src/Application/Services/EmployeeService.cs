using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;

namespace EmployeeManagement.Application.Services;

/// <summary>
/// Service for employee management operations
/// </summary>
public class EmployeeService
{
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(
        int page, 
        int pageSize, 
        int? departmentId = null, 
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _unitOfWork.Employees.GetPagedAsync(
            page, pageSize, departmentId, search, cancellationToken);

        return new PagedResult<EmployeeDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);
        if (employee == null)
            throw new NotFoundException(nameof(Employee), id);

        return MapToDto(employee);
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        // Generate employee code by finding the highest existing code
        var allEmployees = await _unitOfWork.Employees.GetAllAsync(cancellationToken);
        var maxCode = allEmployees
            .Select(e => e.EmployeeCode)
            .Where(code => code.StartsWith("EMP-") && code.Length > 4)
            .Select(code => 
            {
                var numPart = code.Substring(4);
                return int.TryParse(numPart, out var num) ? num : 0;
            })
            .DefaultIfEmpty(0)
            .Max();
        
        var employeeCode = $"EMP-{(maxCode + 1):D5}";

        var employee = new Employee
        {
            EmployeeCode = employeeCode,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DepartmentId = dto.DepartmentId,
            JobTitle = dto.JobTitle,
            DateOfJoining = dto.DateOfJoining,
            Salary = dto.Salary,
            Address = dto.Address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Employees.AddAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(employee);
    }

    public async Task<EmployeeDto> UpdateEmployeeAsync(long id, UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);
        if (employee == null)
            throw new NotFoundException(nameof(Employee), id);

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Phone = dto.Phone;
        employee.DepartmentId = dto.DepartmentId;
        employee.JobTitle = dto.JobTitle;
        employee.DateOfJoining = dto.DateOfJoining;
        employee.Salary = dto.Salary;
        employee.Address = dto.Address;
        employee.IsActive = dto.IsActive;
        employee.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Employees.UpdateAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(employee);
    }

    public async Task DeleteEmployeeAsync(long id, CancellationToken cancellationToken = default)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id, cancellationToken);
        if (employee == null)
            throw new NotFoundException(nameof(Employee), id);

        await _unitOfWork.Employees.DeleteAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<BulkOperationResultDto> BulkOperationAsync(
        BulkEmployeeOperationDto dto, 
        CancellationToken cancellationToken = default)
    {
        var result = new BulkOperationResultDto();

        for (int i = 0; i < dto.Employees.Count; i++)
        {
            var item = dto.Employees[i];
            try
            {
                switch (item.Action.ToLower())
                {
                    case "create":
                        await CreateEmployeeAsync(new CreateEmployeeDto
                        {
                            FirstName = item.FirstName,
                            LastName = item.LastName,
                            Email = item.Email,
                            Phone = item.Phone,
                            DepartmentId = item.DepartmentId,
                            JobTitle = item.JobTitle,
                            DateOfJoining = item.DateOfJoining ?? DateTime.UtcNow,
                            Salary = item.Salary ?? 0,
                            Address = item.Address
                        }, cancellationToken);
                        result.SuccessCount++;
                        break;

                    case "update":
                        if (item.Id.HasValue)
                        {
                            await UpdateEmployeeAsync(item.Id.Value, new UpdateEmployeeDto
                            {
                                FirstName = item.FirstName,
                                LastName = item.LastName,
                                Email = item.Email,
                                Phone = item.Phone,
                                DepartmentId = item.DepartmentId,
                                JobTitle = item.JobTitle,
                                DateOfJoining = item.DateOfJoining ?? DateTime.UtcNow,
                                Salary = item.Salary ?? 0,
                                Address = item.Address,
                                IsActive = true
                            }, cancellationToken);
                            result.SuccessCount++;
                        }
                        break;

                    case "delete":
                        if (item.Id.HasValue)
                        {
                            await DeleteEmployeeAsync(item.Id.Value, cancellationToken);
                            result.SuccessCount++;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                result.FailureCount++;
                result.Errors.Add(new BulkOperationErrorDto
                {
                    RowIndex = i,
                    Email = item.Email,
                    Error = ex.Message
                });
            }
        }

        return result;
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department?.Name,
            JobTitle = employee.JobTitle,
            DateOfJoining = employee.DateOfJoining,
            Salary = employee.Salary,
            Address = employee.Address,
            IsActive = employee.IsActive
        };
    }
}

