namespace EmployeeManagement.Application.DTOs.Auth;

/// <summary>
/// DTO for user registration (Admin only)
/// </summary>
public class RegisterUserDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

