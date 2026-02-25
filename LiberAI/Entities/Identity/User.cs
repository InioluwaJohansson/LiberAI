using LiberAI.Contracts;
using LiberAI.Entities;
using LiberAI.Models.Enums;

namespace LiberAI.Entities.Identity;

public class User : AuditableEntity
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserDetails UserDetails { get; set; }
    public string GoogleId { get; set; } = "";
    public string GoogleAccessToken { get; set; } = "";
    public string GoogleRefreshToken { get; set; } = "";
    public DateTime GoogleTokenExpiry { get; set; }
}
