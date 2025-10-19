using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Salaries;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;

namespace EmployeeManagement.Application.Services;

/// <summary>
/// Service for salary management operations
/// </summary>
public class SalaryService
{
    private readonly IUnitOfWork _unitOfWork;

    public SalaryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SalaryRecordDto>> GetSalariesAsync(
        long? employeeId = null,
        string? month = null,
        CancellationToken cancellationToken = default)
    {
        var query = await _unitOfWork.SalaryRecords.GetAllAsync(cancellationToken);

        if (employeeId.HasValue)
            query = query.Where(s => s.EmployeeId == employeeId.Value);

        if (!string.IsNullOrEmpty(month))
            query = query.Where(s => s.Month == month);

        var salaries = query.ToList();
        var dtos = new List<SalaryRecordDto>();

        foreach (var salary in salaries)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(salary.EmployeeId, cancellationToken);
            dtos.Add(MapToDto(salary, employee!));
        }

        return dtos;
    }

    public async Task<List<SalaryRecordDto>> GenerateSalaryAsync(
        GenerateSalaryDto dto,
        CancellationToken cancellationToken = default)
    {
        var employees = dto.EmployeeIds != null && dto.EmployeeIds.Any()
            ? await _unitOfWork.Employees.FindAsync(e => dto.EmployeeIds.Contains(e.Id) && e.IsActive, cancellationToken)
            : await _unitOfWork.Employees.FindAsync(e => e.IsActive, cancellationToken);

        var salaryRecords = new List<SalaryRecordDto>();

        foreach (var employee in employees)
        {
            var existing = await _unitOfWork.SalaryRecords.FindAsync(
                s => s.EmployeeId == employee.Id && s.Month == dto.Month, cancellationToken);

            if (!existing.Any())
            {
                var basic = employee.Salary * 0.7m;
                var allowances = employee.Salary * 0.3m;
                var deductions = employee.Salary * 0.1m;
                var netPay = basic + allowances - deductions;

                var salaryRecord = new SalaryRecord
                {
                    EmployeeId = employee.Id,
                    Month = dto.Month,
                    Basic = basic,
                    Allowances = allowances,
                    Deductions = deductions,
                    NetPay = netPay
                };

                await _unitOfWork.SalaryRecords.AddAsync(salaryRecord, cancellationToken);
                salaryRecords.Add(MapToDto(salaryRecord, employee));
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return salaryRecords;
    }

    private static SalaryRecordDto MapToDto(SalaryRecord salary, Employee employee)
    {
        return new SalaryRecordDto
        {
            Id = salary.Id,
            EmployeeId = salary.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            Month = salary.Month,
            Basic = salary.Basic,
            Allowances = salary.Allowances,
            Deductions = salary.Deductions,
            NetPay = salary.NetPay,
            PaidOn = salary.PaidOn
        };
    }
}

