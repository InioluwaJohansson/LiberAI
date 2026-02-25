using Microsoft.EntityFrameworkCore;
using LiberAI.Context;
using LiberAI.Entities;
using LiberAI.Interfaces.Respositories;
using LiberAI.Entities.Identity;

namespace LiberAI.Implementations.Respositories;

public class PromptFilesRepo : BaseRepository<PromptFiles>, IPromptFilesRepo
{
    public PromptFilesRepo(LiberAIContext _context)
    {
        context = _context;
    }
}
public class PromptResponseFilesRepo : BaseRepository<PromptResponseFiles>, IPromptResponseFilesRepo
{
    public PromptResponseFilesRepo(LiberAIContext _context)
    {
        context = _context;
    }
}