using LiberAI.Entities;
namespace LiberAI.Interfaces.Respositories;

public interface ICustomerRepo : IRepo<Customer>
{
    Task<Customer?> GetById(int userId);
}