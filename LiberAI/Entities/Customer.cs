using LiberAI.Contracts;
using LiberAI.Entities.Identity;
namespace LiberAI.Entities;

public class Customer : AuditableEntity
{
    public string CustomerId = Guid.NewGuid().ToString().Substring(0,12);
    public int UserId { get; set; }
    public User User {get; set;}
}
