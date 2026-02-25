using Microsoft.EntityFrameworkCore;
using LiberAI.Context;
using LiberAI.Entities;
using LiberAI.Interfaces.Respositories;

namespace LiberAI.Implementations.Respositories;

public class SubscriptionPlanRepo : BaseRepository<SubscriptionPlan>, ISubscriptionPlanRepo
{
    public SubscriptionPlanRepo(LiberAIContext _context)
    {
        context = _context;
    }
}

