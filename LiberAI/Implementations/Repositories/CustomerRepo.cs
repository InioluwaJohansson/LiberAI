using Microsoft.EntityFrameworkCore;
using LiberAI.Context;
using LiberAI.Entities;
using LiberAI.Interfaces.Respositories;

namespace LiberAI.Implementations.Respositories;

public class CustomerRepo : BaseRepository<Customer>, ICustomerRepo
{
    public CustomerRepo(LiberAIContext _context)
    {
        context = _context;
    }
    public async Task<Customer?> GetById(int userId)
    {
        return await context.Customers.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == userId && c.IsDeleted == false);
    }
}

