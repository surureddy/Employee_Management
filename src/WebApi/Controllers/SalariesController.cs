using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Reports;
using EmployeeManagement.Application.DTOs.Salaries;
using EmployeeManagement.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR")]
public class SalariesController : ControllerBase
{
    private readonly SalaryService _salaryService;
    private readonly IReportService _reportService;

    public SalariesController(SalaryService salaryService, IReportService reportService)
    {
        _salaryService = salaryService;
        _reportService = reportService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<SalaryRecordDto>>>> GetSalaries(
        [FromQuery] long? employeeId = null,
        [FromQuery] string? month = null,
        CancellationToken cancellationToken = default)
    {
        var salaries = await _salaryService.GetSalariesAsync(employeeId, month, cancellationToken);
        return Ok(ApiResponse<IEnumerable<SalaryRecordDto>>.SuccessResponse(salaries));
    }

    [HttpPost("generate")]
    public async Task<ActionResult<ApiResponse<List<SalaryRecordDto>>>> GenerateSalary(
        [FromBody] GenerateSalaryDto dto,
        CancellationToken cancellationToken)
    {
        var salaries = await _salaryService.GenerateSalaryAsync(dto, cancellationToken);
        return Ok(ApiResponse<List<SalaryRecordDto>>.SuccessResponse(salaries));
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportSalaries(
        [FromQuery] long? employeeId = null,
        [FromQuery] string? month = null,
        CancellationToken cancellationToken = default)
    {
        var filter = new SalaryReportFilterDto
        {
            EmployeeId = employeeId,
            Month = month
        };

        var excelData = await _reportService.GenerateSalaryReportExcelAsync(filter, cancellationToken);
        return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"salaries_{DateTime.Now:yyyyMMdd}.xlsx");
    }
}

