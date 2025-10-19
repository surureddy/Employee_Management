using EmployeeManagement.Core.Entities;
using System.Security.Claims;

namespace EmployeeManagement.Application.Contracts;

/// <summary>
/// Service interface for JWT token generation and validation
/// </summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}

