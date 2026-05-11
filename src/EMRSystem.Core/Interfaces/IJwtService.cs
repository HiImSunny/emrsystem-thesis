using System.Security.Claims;

namespace EMRSystem.Core.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(int userId, string username, string role);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
    DateTime GetTokenExpiration();
}
