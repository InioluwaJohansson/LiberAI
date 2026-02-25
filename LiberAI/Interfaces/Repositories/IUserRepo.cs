using LiberAI.Entities.Identity;
namespace LiberAI.Interfaces.Respositories;
public interface IUserRepo : IRepo<User>
{
}
public interface IRoleRepo : IRepo<Role>
{
}
public interface IUserRoleRepo : IRepo<UserRole>
{
}