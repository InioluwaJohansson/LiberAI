using LiberAI.Contracts;
using LiberAI.Entities;
using LiberAI.Models.Enums;

namespace LiberAI.Entities.Identity;

public class Role : AuditableEntity
{
    public string RoleName {get; set;}
    public string RoleDescription {get; set;}
}