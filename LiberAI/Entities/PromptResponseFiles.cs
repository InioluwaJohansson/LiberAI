using LiberAI.Contracts;
public class PromptResponseFiles : AuditableEntity
{
    public int ConversationId {get; set;}
    public string FileName {get; set;}
    public string FilesUrl {get; set;}
}