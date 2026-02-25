using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using LiberAI.Entities;
using LiberAI.Entities.Identity;
using Microsoft.CodeAnalysis;
namespace LiberAI.Context;

public class LiberAIContext: DbContext
{
    public LiberAIContext(DbContextOptions<LiberAIContext> optionsBuilder): base(optionsBuilder)
    {
    }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Administrator> Administrators { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<UserSubscription> UserSubscriptions { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Course> Courses {get; set;}
    public DbSet<TimeTable> TimeTables {get; set;}
    public DbSet<TimeTableItems> TimeTablesItems {get; set;}
    public DbSet<UserDetails> UserDetails {get; set;}
    public DbSet<Analytic> Analytics { get; set; }
}
