using LiberAI.Contracts;
using LiberAI.Entities.Identity;
using LiberAI.Models.Enums;
namespace LiberAI.Entities;

public class Projects : AuditableEntity
{
    public string ProjectName {get; set;}
    public ProjectType ProjectType {get; set;}
}