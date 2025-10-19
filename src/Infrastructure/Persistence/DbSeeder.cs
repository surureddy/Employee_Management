using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Persistence;

/// <summary>
/// Seeds initial data to the database
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Check if data already exists
        if (await context.Users.AnyAsync())
            return;

        // Seed Admin User
        var admin = new User
        {
            Email = "admin@employeemanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            FullName = "System Administrator",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Seed HR User
        var hr = new User
        {
            Email = "hr@employeemanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("HR@123"),
            FullName = "HR Manager",
            Role = UserRole.HR,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Seed Employee User
        var employee = new User
        {
            Email = "employee@employeemanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
            FullName = "John Doe",
            Role = UserRole.Employee,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(admin, hr, employee);

        // Seed Departments
        var itDept = new Department
        {
            Name = "Information Technology",
            CreatedAt = DateTime.UtcNow
        };

        var hrDept = new Department
        {
            Name = "Human Resources",
            CreatedAt = DateTime.UtcNow
        };

        var financeDept = new Department
        {
            Name = "Finance",
            CreatedAt = DateTime.UtcNow
        };

        context.Departments.AddRange(itDept, hrDept, financeDept);

        await context.SaveChangesAsync();

        // Seed Sample Employees
        var employees = new List<Employee>
        {
            new Employee
            {
                EmployeeCode = "EMP-00001",
                FirstName = "Amit",
                LastName = "Kumar",
                Email = "amit.kumar@company.com",
                Phone = "+91-9876543210",
                DepartmentId = itDept.Id,
                JobTitle = "Software Engineer",
                DateOfJoining = new DateTime(2024, 1, 15),
                Salary = 50000,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Employee
            {
                EmployeeCode = "EMP-00002",
                FirstName = "Priya",
                LastName = "Sharma",
                Email = "priya.sharma@company.com",
                Phone = "+91-9876543211",
                DepartmentId = hrDept.Id,
                JobTitle = "HR Executive",
                DateOfJoining = new DateTime(2024, 2, 1),
                Salary = 40000,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Employee
            {
                EmployeeCode = "EMP-00003",
                FirstName = "Rahul",
                LastName = "Verma",
                Email = "rahul.verma@company.com",
                Phone = "+91-9876543212",
                DepartmentId = financeDept.Id,
                JobTitle = "Accountant",
                DateOfJoining = new DateTime(2024, 3, 10),
                Salary = 45000,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        context.Employees.AddRange(employees);
        await context.SaveChangesAsync();
    }
}

