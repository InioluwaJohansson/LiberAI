using LiberAI.Contracts;
using LiberAI.Entities;
using LiberAI.Models.Enums;

namespace LiberAI.Entities.Identity;

public class UserRole : AuditableEntity
{
    public int UserId {get; set;}
    public int RoleId {get; set;}
    public User User {get; set;}
    public Role Role {get; set;}
}