using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService _employeeService;
    private readonly IReportService _reportService;

    public EmployeesController(EmployeeService employeeService, IReportService reportService)
    {
        _employeeService = employeeService;
        _reportService = reportService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<EmployeeDto>>>> GetEmployees(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? departmentId = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _employeeService.GetEmployeesAsync(page, pageSize, departmentId, search, cancellationToken);
        return Ok(ApiResponse<PagedResult<EmployeeDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetEmployee(
        long id,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<EmployeeDto>.SuccessResponse(employee));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> CreateEmployee(
        [FromBody] CreateEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeService.CreateEmployeeAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, ApiResponse<EmployeeDto>.SuccessResponse(employee));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> UpdateEmployee(
        long id,
        [FromBody] UpdateEmployeeDto dto,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeService.UpdateEmployeeAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<EmployeeDto>.SuccessResponse(employee));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteEmployee(
        long id,
        CancellationToken cancellationToken)
    {
        await _employeeService.DeleteEmployeeAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.SuccessResponse(new { message = "Employee deleted successfully" }));
    }

    [HttpPost("bulk")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<ApiResponse<BulkOperationResultDto>>> BulkOperation(
        [FromBody] BulkEmployeeOperationDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _employeeService.BulkOperationAsync(dto, cancellationToken);
        return Ok(ApiResponse<BulkOperationResultDto>.SuccessResponse(result));
    }

    [HttpGet("export")]
    [Authorize(Roles = "Admin,HR")]
    public async Task<IActionResult> ExportEmployees(
        [FromQuery] string format = "pdf",
        [FromQuery] int? departmentId = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var filter = new EmployeeManagement.Application.DTOs.Reports.EmployeeReportFilterDto
        {
            DepartmentId = departmentId,
            Search = search
        };

        if (format.ToLower() == "excel")
        {
            var excelData = await _reportService.GenerateEmployeeDirectoryExcelAsync(filter, cancellationToken);
            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"employees_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        else
        {
            var pdfData = await _reportService.GenerateEmployeeDirectoryPdfAsync(filter, cancellationToken);
            return File(pdfData, "application/pdf", $"employees_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}

