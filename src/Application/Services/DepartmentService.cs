using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;

namespace EmployeeManagement.Application.Services;

/// <summary>
/// Service for department management operations
/// </summary>
public class DepartmentService
{
    private readonly IUnitOfWork _unitOfWork;

    public DepartmentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        var departments = await _unitOfWork.Departments.GetAllAsync(cancellationToken);
        return departments.Select(MapToDto);
    }

    public async Task<DepartmentDto> GetDepartmentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id, cancellationToken);
        if (department == null)
            throw new NotFoundException(nameof(Department), id);

        return MapToDto(department);
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto, CancellationToken cancellationToken = default)
    {
        var department = new Department
        {
            Name = dto.Name,
            ManagerId = dto.ManagerId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Departments.AddAsync(department, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(department);
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto, CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id, cancellationToken);
        if (department == null)
            throw new NotFoundException(nameof(Department), id);

        department.Name = dto.Name;
        department.ManagerId = dto.ManagerId;

        await _unitOfWork.Departments.UpdateAsync(department, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(department);
    }

    public async Task DeleteDepartmentAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id, cancellationToken);
        if (department == null)
            throw new NotFoundException(nameof(Department), id);

        await _unitOfWork.Departments.DeleteAsync(department, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static DepartmentDto MapToDto(Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            ManagerId = department.ManagerId,
            ManagerName = department.Manager?.FullName,
            CreatedAt = department.CreatedAt
        };
    }
}

