using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Attendance;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Enums;
using EmployeeManagement.Core.Exceptions;

namespace EmployeeManagement.Application.Services;

/// <summary>
/// Service for attendance management operations
/// </summary>
public class AttendanceService
{
    private readonly IUnitOfWork _unitOfWork;

    public AttendanceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AttendanceDto> ClockAsync(ClockRequestDto dto, CancellationToken cancellationToken = default)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeId, cancellationToken);
        if (employee == null)
            throw new NotFoundException(nameof(Employee), dto.EmployeeId);

        var today = DateTime.UtcNow.Date;
        var attendance = await _unitOfWork.Attendance.GetByEmployeeAndDateAsync(dto.EmployeeId, today, cancellationToken);

        if (attendance == null)
        {
            // Clock In
            attendance = new Attendance
            {
                EmployeeId = dto.EmployeeId,
                Date = today,
                ClockIn = DateTime.UtcNow,
                Status = AttendanceStatus.Present
            };
            await _unitOfWork.Attendance.AddAsync(attendance, cancellationToken);
        }
        else if (attendance.ClockOut == null)
        {
            // Clock Out
            attendance.ClockOut = DateTime.UtcNow;
            if (attendance.ClockIn.HasValue)
            {
                var hours = (attendance.ClockOut.Value - attendance.ClockIn.Value).TotalHours;
                attendance.HoursWorked = (decimal)hours;
            }
            await _unitOfWork.Attendance.UpdateAsync(attendance, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(attendance, employee);
    }

    public async Task<AttendanceDto> ManualAttendanceAsync(ManualAttendanceDto dto, CancellationToken cancellationToken = default)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeId, cancellationToken);
        if (employee == null)
            throw new NotFoundException(nameof(Employee), dto.EmployeeId);

        var attendance = await _unitOfWork.Attendance.GetByEmployeeAndDateAsync(dto.EmployeeId, dto.Date, cancellationToken);

        if (attendance == null)
        {
            attendance = new Attendance
            {
                EmployeeId = dto.EmployeeId,
                Date = dto.Date,
                ClockIn = dto.ClockIn,
                ClockOut = dto.ClockOut,
                Status = Enum.Parse<AttendanceStatus>(dto.Status),
                Notes = dto.Notes
            };
            await _unitOfWork.Attendance.AddAsync(attendance, cancellationToken);
        }
        else
        {
            attendance.ClockIn = dto.ClockIn;
            attendance.ClockOut = dto.ClockOut;
            attendance.Status = Enum.Parse<AttendanceStatus>(dto.Status);
            attendance.Notes = dto.Notes;
            await _unitOfWork.Attendance.UpdateAsync(attendance, cancellationToken);
        }

        if (attendance.ClockIn.HasValue && attendance.ClockOut.HasValue)
        {
            var hours = (attendance.ClockOut.Value - attendance.ClockIn.Value).TotalHours;
            attendance.HoursWorked = (decimal)hours;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(attendance, employee);
    }

    public async Task<PagedResult<AttendanceDto>> GetAttendanceAsync(
        int page,
        int pageSize,
        long? employeeId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _unitOfWork.Attendance.GetPagedAsync(
            page, pageSize, employeeId, from, to, cancellationToken);

        // Employee is already loaded by the repository through Include
        var dtos = items.Select(item => MapToDto(item, item.Employee)).ToList();

        return new PagedResult<AttendanceDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    private static AttendanceDto MapToDto(Attendance attendance, Employee employee)
    {
        return new AttendanceDto
        {
            Id = attendance.Id,
            EmployeeId = attendance.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            Date = attendance.Date,
            ClockIn = attendance.ClockIn,
            ClockOut = attendance.ClockOut,
            HoursWorked = attendance.HoursWorked,
            Status = attendance.Status.ToString(),
            Notes = attendance.Notes
        };
    }
}

