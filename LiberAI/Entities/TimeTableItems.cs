using LiberAI.Contracts;

namespace LiberAI.Entities;
public class TimeTableItems : AuditableEntity
{
    public int CourseId {get; set;}
    public int UserId {get; set;}
    public DateOnly Time {get; set;}
    public Course Course {get; set;}
}