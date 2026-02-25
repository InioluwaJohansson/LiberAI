using LiberAI.Contracts;

namespace LiberAI.Entities;
public class Course : AuditableEntity
{
    public string CourseCode {get; set;}
    public string CourseTitle {get; set;}
    public DateOnly Date {get; set;}
}