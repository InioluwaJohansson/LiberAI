using LiberAI.Models.DTOs;
namespace LiberAI.Authentication;
public interface IJWTAuthentication
{
    string GenerateToken(LoginResponse loginResponse);
}
