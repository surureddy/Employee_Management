using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Attendance;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Reports;
using EmployeeManagement.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly AttendanceService _attendanceService;
    private readonly IReportService _reportService;

    public AttendanceController(AttendanceService attendanceService, IReportService reportService)
    {
        _attendanceService = attendanceService;
        _reportService = reportService;
    }

    [HttpPost("clock")]
    public async Task<ActionResult<ApiResponse<AttendanceDto>>> Clock(
        [FromBody] ClockRequestDto dto,
        CancellationToken cancellationToken)
    {
        var attendance = await _attendanceService.ClockAsync(dto, cancellationToken);
        return Ok(ApiResponse<AttendanceDto>.SuccessResponse(attendance));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<AttendanceDto>>>> GetAttendance(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] long? employeeId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _attendanceService.GetAttendanceAsync(page, pageSize, employeeId, from, to, cancellationToken);
        return Ok(ApiResponse<PagedResult<AttendanceDto>>.SuccessResponse(result));
    }

    [HttpPost("manual")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<AttendanceDto>>> ManualAttendance(
        [FromBody] ManualAttendanceDto dto,
        CancellationToken cancellationToken)
    {
        var attendance = await _attendanceService.ManualAttendanceAsync(dto, cancellationToken);
        return Ok(ApiResponse<AttendanceDto>.SuccessResponse(attendance));
    }

    [HttpGet("export")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> ExportAttendance(
        [FromQuery] string format = "pdf",
        [FromQuery] long? employeeId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var filter = new AttendanceReportFilterDto
        {
            EmployeeId = employeeId,
            From = from,
            To = to
        };

        if (format.ToLower() == "excel")
        {
            var excelData = await _reportService.GenerateAttendanceReportExcelAsync(filter, cancellationToken);
            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"attendance_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        else
        {
            var pdfData = await _reportService.GenerateAttendanceReportPdfAsync(filter, cancellationToken);
            return File(pdfData, "application/pdf", $"attendance_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}

