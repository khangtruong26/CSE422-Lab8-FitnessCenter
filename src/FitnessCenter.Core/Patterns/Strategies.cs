using FitnessCenter.Core.Domain;

namespace FitnessCenter.Core.Patterns;

public interface IFeeCalculationStrategy
{
    decimal CalculateTotalFee(MembershipPlan plan, int months);
}

public sealed class StandardFeeStrategy : IFeeCalculationStrategy
{
    public decimal CalculateTotalFee(MembershipPlan plan, int months)
    {
        if (months <= 0)
            throw new ArgumentOutOfRangeException(nameof(months), "Months must be greater than zero.");

        decimal discount = months switch
        {
            >= 12 => 0.15m,
            >= 6 => 0.10m,
            >= 3 => 0.05m,
            _ => 0m
        };

        return plan.MonthlyFee * months * (1m - discount);
    }
}

public sealed class PromotionalFeeStrategy : IFeeCalculationStrategy
{
    private readonly decimal _extraPromoDiscount;

    public PromotionalFeeStrategy(decimal extraPromoDiscount = 0.05m)
    {
        if (extraPromoDiscount is < 0 or >= 1)
            throw new ArgumentOutOfRangeException(nameof(extraPromoDiscount));
        _extraPromoDiscount = extraPromoDiscount;
    }

    public decimal CalculateTotalFee(MembershipPlan plan, int months)
    {
        if (months <= 0)
            throw new ArgumentOutOfRangeException(nameof(months), "Months must be greater than zero.");

        decimal baseDiscount = months switch
        {
            >= 12 => 0.15m,
            >= 6 => 0.10m,
            >= 3 => 0.05m,
            _ => 0m
        };

        decimal combinedDiscount = Math.Min(0.50m, baseDiscount + _extraPromoDiscount);
        return plan.MonthlyFee * months * (1m - combinedDiscount);
    }
}
