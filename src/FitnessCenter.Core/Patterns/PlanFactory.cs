using FitnessCenter.Core.Domain;

namespace FitnessCenter.Core.Patterns;

public interface IMembershipPlanFactory
{
    MembershipPlan CreatePlan(PlanType type);
}

public sealed class MembershipPlanFactory : IMembershipPlanFactory
{
    public MembershipPlan CreatePlan(PlanType type) => type switch
    {
        PlanType.Basic => new BasicPlan(),
        PlanType.Standard => new StandardPlan(),
        PlanType.Vip => new VipPlan(),
        _ => throw new ArgumentOutOfRangeException(nameof(type), "Unsupported plan type.")
    };
}
