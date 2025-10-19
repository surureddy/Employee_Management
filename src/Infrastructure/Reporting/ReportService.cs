using EmployeeManagement.Application.Contracts;
using EmployeeManagement.Application.DTOs.Reports;
using EmployeeManagement.Core.Entities;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EmployeeManagement.Infrastructure.Reporting;

/// <summary>
/// Service for generating reports in PDF and Excel formats
/// </summary>
public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GenerateEmployeeDirectoryPdfAsync(EmployeeReportFilterDto filter, CancellationToken cancellationToken = default)
    {
        var employees = await _unitOfWork.Employees.GetAllAsync(cancellationToken);
        
        if (filter.DepartmentId.HasValue)
            employees = employees.Where(e => e.DepartmentId == filter.DepartmentId.Value);
        
        if (filter.IsActive.HasValue)
            employees = employees.Where(e => e.IsActive == filter.IsActive.Value);
        
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            employees = employees.Where(e =>
                e.FirstName.ToLower().Contains(search) ||
                e.LastName.ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search));
        }

        var employeeList = employees.ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Text("Employee Directory Report")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.ConstantColumn(80);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Code");
                            header.Cell().Element(CellStyle).Text("Name");
                            header.Cell().Element(CellStyle).Text("Email");
                            header.Cell().Element(CellStyle).Text("Job Title");
                            header.Cell().Element(CellStyle).Text("Department");

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                            }
                        });

                        foreach (var employee in employeeList)
                        {
                            table.Cell().Element(CellStyle).Text(employee.EmployeeCode);
                            table.Cell().Element(CellStyle).Text($"{employee.FirstName} {employee.LastName}");
                            table.Cell().Element(CellStyle).Text(employee.Email);
                            table.Cell().Element(CellStyle).Text(employee.JobTitle);
                            table.Cell().Element(CellStyle).Text(employee.Department?.Name ?? "N/A");

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                            }
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on: ");
                        x.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).SemiBold();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateEmployeeDirectoryExcelAsync(EmployeeReportFilterDto filter, CancellationToken cancellationToken = default)
    {
        var employees = await _unitOfWork.Employees.GetAllAsync(cancellationToken);
        
        if (filter.DepartmentId.HasValue)
            employees = employees.Where(e => e.DepartmentId == filter.DepartmentId.Value);
        
        if (filter.IsActive.HasValue)
            employees = employees.Where(e => e.IsActive == filter.IsActive.Value);
        
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            employees = employees.Where(e =>
                e.FirstName.ToLower().Contains(search) ||
                e.LastName.ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search));
        }

        var employeeList = employees.ToList();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Employees");

        worksheet.Cell(1, 1).Value = "Employee Code";
        worksheet.Cell(1, 2).Value = "First Name";
        worksheet.Cell(1, 3).Value = "Last Name";
        worksheet.Cell(1, 4).Value = "Email";
        worksheet.Cell(1, 5).Value = "Phone";
        worksheet.Cell(1, 6).Value = "Department";
        worksheet.Cell(1, 7).Value = "Job Title";
        worksheet.Cell(1, 8).Value = "Date of Joining";
        worksheet.Cell(1, 9).Value = "Salary";
        worksheet.Cell(1, 10).Value = "Is Active";

        worksheet.Range(1, 1, 1, 10).Style.Font.Bold = true;
        worksheet.Range(1, 1, 1, 10).Style.Fill.BackgroundColor = XLColor.LightBlue;

        var row = 2;
        foreach (var employee in employeeList)
        {
            worksheet.Cell(row, 1).Value = employee.EmployeeCode;
            worksheet.Cell(row, 2).Value = employee.FirstName;
            worksheet.Cell(row, 3).Value = employee.LastName;
            worksheet.Cell(row, 4).Value = employee.Email;
            worksheet.Cell(row, 5).Value = employee.Phone;
            worksheet.Cell(row, 6).Value = employee.Department?.Name ?? "N/A";
            worksheet.Cell(row, 7).Value = employee.JobTitle;
            worksheet.Cell(row, 8).Value = employee.DateOfJoining.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 9).Value = employee.Salary;
            worksheet.Cell(row, 10).Value = employee.IsActive ? "Yes" : "No";
            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> GenerateAttendanceReportPdfAsync(AttendanceReportFilterDto filter, CancellationToken cancellationToken = default)
    {
        // Use GetPagedAsync with a large page size to get all records with proper includes
        var (items, _) = await _unitOfWork.Attendance.GetPagedAsync(
            page: 1, 
            pageSize: int.MaxValue, 
            employeeId: filter.EmployeeId, 
            from: filter.From, 
            to: filter.To, 
            cancellationToken);

        var attendanceList = items.OrderByDescending(a => a.Date).ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Text("Attendance Report")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.ConstantColumn(100);
                            columns.ConstantColumn(100);
                            columns.ConstantColumn(100);
                            columns.ConstantColumn(80);
                            columns.ConstantColumn(80);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Employee");
                            header.Cell().Element(CellStyle).Text("Date");
                            header.Cell().Element(CellStyle).Text("Clock In");
                            header.Cell().Element(CellStyle).Text("Clock Out");
                            header.Cell().Element(CellStyle).Text("Hours");
                            header.Cell().Element(CellStyle).Text("Status");

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                            }
                        });

                        foreach (var record in attendanceList)
                        {
                            table.Cell().Element(CellStyle).Text($"{record.Employee.FirstName} {record.Employee.LastName}");
                            table.Cell().Element(CellStyle).Text(record.Date.ToString("yyyy-MM-dd"));
                            table.Cell().Element(CellStyle).Text(record.ClockIn?.ToString("HH:mm") ?? "-");
                            table.Cell().Element(CellStyle).Text(record.ClockOut?.ToString("HH:mm") ?? "-");
                            table.Cell().Element(CellStyle).Text(record.HoursWorked?.ToString("F2") ?? "-");
                            table.Cell().Element(CellStyle).Text(record.Status.ToString());

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                            }
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on: ");
                        x.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).SemiBold();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateAttendanceReportExcelAsync(AttendanceReportFilterDto filter, CancellationToken cancellationToken = default)
    {
        // Use GetPagedAsync with a large page size to get all records with proper includes
        var (items, _) = await _unitOfWork.Attendance.GetPagedAsync(
            page: 1, 
            pageSize: int.MaxValue, 
            employeeId: filter.EmployeeId, 
            from: filter.From, 
            to: filter.To, 
            cancellationToken);

        var attendanceList = items.OrderByDescending(a => a.Date).ToList();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Attendance");

        worksheet.Cell(1, 1).Value = "Employee Code";
        worksheet.Cell(1, 2).Value = "Employee Name";
        worksheet.Cell(1, 3).Value = "Date";
        worksheet.Cell(1, 4).Value = "Clock In";
        worksheet.Cell(1, 5).Value = "Clock Out";
        worksheet.Cell(1, 6).Value = "Hours Worked";
        worksheet.Cell(1, 7).Value = "Status";
        worksheet.Cell(1, 8).Value = "Notes";

        worksheet.Range(1, 1, 1, 8).Style.Font.Bold = true;
        worksheet.Range(1, 1, 1, 8).Style.Fill.BackgroundColor = XLColor.LightBlue;

        var row = 2;
        foreach (var record in attendanceList)
        {
            worksheet.Cell(row, 1).Value = record.Employee.EmployeeCode;
            worksheet.Cell(row, 2).Value = $"{record.Employee.FirstName} {record.Employee.LastName}";
            worksheet.Cell(row, 3).Value = record.Date.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 4).Value = record.ClockIn?.ToString("HH:mm:ss") ?? "-";
            worksheet.Cell(row, 5).Value = record.ClockOut?.ToString("HH:mm:ss") ?? "-";
            worksheet.Cell(row, 6).Value = record.HoursWorked?.ToString("F2") ?? "-";
            worksheet.Cell(row, 7).Value = record.Status.ToString();
            worksheet.Cell(row, 8).Value = record.Notes ?? "";
            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> GenerateSalaryReportExcelAsync(SalaryReportFilterDto filter, CancellationToken cancellationToken = default)
    {
        // Get all salary records
        var salaries = await _unitOfWork.SalaryRecords.GetAllAsync(cancellationToken);
        
        if (filter.EmployeeId.HasValue)
            salaries = salaries.Where(s => s.EmployeeId == filter.EmployeeId.Value);
        
        if (!string.IsNullOrEmpty(filter.Month))
            salaries = salaries.Where(s => s.Month == filter.Month);

        var salaryList = salaries.OrderByDescending(s => s.Month).ToList();
        
        // Load employee data for each salary record
        foreach (var salary in salaryList)
        {
            salary.Employee = await _unitOfWork.Employees.GetByIdAsync(salary.EmployeeId, cancellationToken) ?? new Employee();
        }

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Salaries");

        worksheet.Cell(1, 1).Value = "Employee Code";
        worksheet.Cell(1, 2).Value = "Employee Name";
        worksheet.Cell(1, 3).Value = "Month";
        worksheet.Cell(1, 4).Value = "Basic";
        worksheet.Cell(1, 5).Value = "Allowances";
        worksheet.Cell(1, 6).Value = "Deductions";
        worksheet.Cell(1, 7).Value = "Net Pay";
        worksheet.Cell(1, 8).Value = "Paid On";

        worksheet.Range(1, 1, 1, 8).Style.Font.Bold = true;
        worksheet.Range(1, 1, 1, 8).Style.Fill.BackgroundColor = XLColor.LightGreen;

        var row = 2;
        foreach (var salary in salaryList)
        {
            worksheet.Cell(row, 1).Value = salary.Employee.EmployeeCode;
            worksheet.Cell(row, 2).Value = $"{salary.Employee.FirstName} {salary.Employee.LastName}";
            worksheet.Cell(row, 3).Value = salary.Month;
            worksheet.Cell(row, 4).Value = salary.Basic;
            worksheet.Cell(row, 5).Value = salary.Allowances;
            worksheet.Cell(row, 6).Value = salary.Deductions;
            worksheet.Cell(row, 7).Value = salary.NetPay;
            worksheet.Cell(row, 8).Value = salary.PaidOn?.ToString("yyyy-MM-dd") ?? "Not Paid";
            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}

