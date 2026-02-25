using LiberAI.Contracts;
using LiberAI.Entities;
using LiberAI.Entities.Identity;
using LiberAI.Models.Enums;

namespace LiberAI.Entities;

public class Administrator : AuditableEntity
{
    public string AdminId = Guid.NewGuid().ToString().Substring(0,17);
    public int UserId { get; set; }
    public User User {get; set;}
}