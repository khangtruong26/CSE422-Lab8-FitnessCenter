namespace FitnessCenter.Part1;

public enum MembershipTier
{
    Basic = 1,
    Standard = 2,
    Vip = 3
}

public class MemberManager
{
    private const decimal BasicMonthlyFee = 500_000m;
    private const decimal StandardMonthlyFee = 800_000m;
    private const decimal VipMonthlyFee = 1_500_000m;

    private readonly List<string> _memberNames = new();

    public IReadOnlyList<string> MemberNames => _memberNames.AsReadOnly();

    public void AddMember(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Member name cannot be empty.", nameof(name));
        }

        _memberNames.Add(name.Trim());
    }

    public decimal CalculateFee(MembershipTier tier, int months)
    {
        if (months <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(months), "Months must be greater than zero.");
        }

        decimal monthlyRate = GetMonthlyRate(tier);
        decimal subtotal = monthlyRate * months;
        decimal discountRate = GetDiscountRate(months);

        return subtotal * (1m - discountRate);
    }

    private static decimal GetMonthlyRate(MembershipTier tier) => tier switch
    {
        MembershipTier.Basic => BasicMonthlyFee,
        MembershipTier.Standard => StandardMonthlyFee,
        MembershipTier.Vip => VipMonthlyFee,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), "Unsupported membership tier.")
    };

    private static decimal GetDiscountRate(int months) => months switch
    {
        >= 12 => 0.15m,
        >= 6 => 0.10m,
        >= 3 => 0.05m,
        _ => 0m
    };
}
