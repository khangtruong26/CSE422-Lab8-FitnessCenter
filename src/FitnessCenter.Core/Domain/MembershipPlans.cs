namespace FitnessCenter.Core.Domain;

public enum PlanType
{
    Basic = 1,
    Standard = 2,
    Vip = 3
}

public abstract class MembershipPlan
{
    public string Name { get; }
    public decimal MonthlyFee { get; }
    public int? MaxClassesPerMonth { get; }

    protected MembershipPlan(string name, decimal monthlyFee, int? maxClassesPerMonth)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Plan name is required.", nameof(name));
        if (monthlyFee <= 0)
            throw new ArgumentOutOfRangeException(nameof(monthlyFee));
        if (maxClassesPerMonth is <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxClassesPerMonth));

        Name = name;
        MonthlyFee = monthlyFee;
        MaxClassesPerMonth = maxClassesPerMonth;
    }

    public bool CanBookMoreClasses(int activeBookingsThisMonth)
        => MaxClassesPerMonth is null || activeBookingsThisMonth < MaxClassesPerMonth.Value;

    public abstract PlanType Type { get; }
}

public sealed class BasicPlan : MembershipPlan
{
    public BasicPlan() : base("Basic", 500_000m, 8) { }
    public override PlanType Type => PlanType.Basic;
}

public sealed class StandardPlan : MembershipPlan
{
    public StandardPlan() : base("Standard", 800_000m, 16) { }
    public override PlanType Type => PlanType.Standard;
}

public sealed class VipPlan : MembershipPlan
{
    public VipPlan() : base("VIP", 1_500_000m, null) { }
    public override PlanType Type => PlanType.Vip;
}
