using LiberAI.Contracts;
using LiberAI.Models.Enums;

namespace LiberAI.Entities;
public class SubscriptionPlan : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public SubscriptionInterval Interval { get; set; }
    public string? Description { get; set; }
    public SubscriptionPlans PlanType { get; set; }
    public string? PaystackPlanCode { get; set; }
}   