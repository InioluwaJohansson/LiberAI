using LiberAI.Contracts;
public class PromptFiles : AuditableEntity
{
    public int ConversationId {get; set;}
    public string FileName {get; set;}
    public string FilesUrl {get; set;}
}