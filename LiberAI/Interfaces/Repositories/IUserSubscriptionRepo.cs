using LiberAI.Entities;
namespace LiberAI.Interfaces.Respositories;

public interface IUserSubscriptionRepo : IRepo<UserSubscription>
{
    Task<IList<UserSubscription>> GetUserSubscriptionsAsync(int userId);
}