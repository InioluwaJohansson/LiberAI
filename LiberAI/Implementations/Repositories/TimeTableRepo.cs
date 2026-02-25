using Microsoft.EntityFrameworkCore;
using LiberAI.Context;
using LiberAI.Entities;
using LiberAI.Interfaces.Respositories;
using LiberAI.Entities.Identity;

namespace LiberAI.Implementations.Respositories;

public class TimeTableRepo : BaseRepository<TimeTable>, ITimeTableRepo
{
    public TimeTableRepo(LiberAIContext _context)
    {
        context = _context;
    }
}
public class TimeTableItemsRepo : BaseRepository<TimeTableItems>, ITimeTableItemsRepo
{
    public TimeTableItemsRepo(LiberAIContext _context)
    {
        context = _context;
    }
}