using LiberAI.Contracts;

namespace LiberAI.Entities;
public class Conversation : AuditableEntity
{
    public int UserId {get; set;}
    public int CourseId {get; set;}
    public int ProjectId {get; set;}
    public string Prompt {get; set;}
    public string PromtFilesUrl {get; set;}
    public string PromptResponse {get; set;}
    public string PromptResponseFiles {get; set;}
}