using LiberAI.Contracts;
using LiberAI.Entities;
using LiberAI.Models.Enums;

namespace LiberAI.Entities.Identity;

public class UserDetails : AuditableEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PictureUrl {get; set;}
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }

}
