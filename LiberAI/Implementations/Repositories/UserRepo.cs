using Microsoft.EntityFrameworkCore;
using LiberAI.Context;
using LiberAI.Entities;
using LiberAI.Interfaces.Respositories;
using LiberAI.Entities.Identity;

namespace LiberAI.Implementations.Respositories;

public class UserRepo : BaseRepository<User>, IUserRepo
{
    public UserRepo(LiberAIContext _context)
    {
        context = _context;
    }
}
public class RoleRepo : BaseRepository<Role>, IRoleRepo
{
    public RoleRepo(LiberAIContext _context)
    {
        context = _context;
    }
}
public class UserRoleRepo : BaseRepository<UserRole>, IUserRoleRepo
{
    public UserRoleRepo(LiberAIContext _context)
    {
        context = _context;
    }
}
