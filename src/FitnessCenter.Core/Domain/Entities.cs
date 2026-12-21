namespace FitnessCenter.Core.Domain;

public abstract class EntityBase
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

public sealed record BookingSummary(
    Guid BookingId,
    string MemberCode,
    string MemberName,
    string ClassName,
    DateTime StartTime,
    DateTime EndTime,
    string Status);

public sealed class ClassCancelledEventArgs : EventArgs
{
    public FitnessClass FitnessClass { get; }
    public IReadOnlyList<Member> AffectedMembers { get; }
    public string Reason { get; }

    public ClassCancelledEventArgs(FitnessClass fitnessClass, IReadOnlyList<Member> affectedMembers, string reason)
    {
        FitnessClass = fitnessClass;
        AffectedMembers = affectedMembers;
        Reason = reason;
    }
}

public sealed class Member : EntityBase
{
    private string _code = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _phone = string.Empty;

    public string Code
    {
        get => _code;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Member code cannot be empty.", nameof(value));
            _code = value.Trim().ToUpperInvariant();
        }
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Full name cannot be empty.", nameof(value));
            _fullName = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Valid email is required.", nameof(value));
            _email = value.Trim();
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Phone number cannot be empty.", nameof(value));
            _phone = value.Trim();
        }
    }

    public MembershipPlan Plan { get; set; }
    public DateTime MembershipStart { get; set; }
    public DateTime MembershipEnd { get; set; }

    public bool IsMembershipActive(DateTime at) => at >= MembershipStart && at <= MembershipEnd;

    public Member(string code, string fullName, string email, string phone, MembershipPlan plan, DateTime membershipStart, DateTime membershipEnd)
    {
        Code = code;
        FullName = fullName;
        Email = email;
        Phone = phone;
        Plan = plan ?? throw new ArgumentNullException(nameof(plan));
        if (membershipEnd <= membershipStart)
            throw new ArgumentException("Membership end date must be after start date.");
        MembershipStart = membershipStart;
        MembershipEnd = membershipEnd;
    }
}

public sealed class Trainer : EntityBase
{
    public string FullName { get; set; }
    public string Specialty { get; set; }

    public Trainer(string fullName, string specialty)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Trainer name cannot be empty.", nameof(fullName));
        FullName = fullName.Trim();
        Specialty = specialty?.Trim() ?? string.Empty;
    }
}

public sealed class FitnessClass : EntityBase
{
    private int _capacity;

    public string Title { get; set; }
    public Guid TrainerId { get; set; }
    public string TrainerName { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsCancelled { get; private set; }

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Capacity must be positive.");
            _capacity = value;
        }
    }

    public event EventHandler<ClassCancelledEventArgs>? ClassCancelled;

    public FitnessClass(string title, Guid trainerId, string trainerName, DateTime startTime, DateTime endTime, int capacity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Class title cannot be empty.", nameof(title));
        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time.");

        Title = title.Trim();
        TrainerId = trainerId;
        TrainerName = trainerName;
        StartTime = startTime;
        EndTime = endTime;
        Capacity = capacity;
    }

    public bool OverlapsWith(FitnessClass other)
        => StartTime < other.EndTime && other.StartTime < EndTime;

    public void Cancel(IReadOnlyList<Member> affectedMembers, string reason)
    {
        if (IsCancelled) return;
        IsCancelled = true;
        ClassCancelled?.Invoke(this, new ClassCancelledEventArgs(this, affectedMembers, reason));
    }
}

public enum BookingStatus
{
    Confirmed = 1,
    CancelledByMember = 2,
    CancelledByClass = 3
}

public sealed class Booking : EntityBase
{
    public Guid MemberId { get; }
    public Guid ClassId { get; }
    public DateTime CreatedAt { get; }
    public BookingStatus Status { get; set; }

    public Booking(Guid memberId, Guid classId)
    {
        MemberId = memberId;
        ClassId = classId;
        CreatedAt = DateTime.UtcNow;
        Status = BookingStatus.Confirmed;
    }

    public bool CountsTowardPlanLimit => Status == BookingStatus.Confirmed;
}

public enum PaymentStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3
}

public sealed class Payment : EntityBase
{
    public Guid MemberId { get; }
    public decimal Amount { get; }
    public DateTime PaidAt { get; }
    public PaymentStatus Status { get; set; }

    public Payment(Guid memberId, decimal amount, PaymentStatus status = PaymentStatus.Completed)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount must be positive.");
        MemberId = memberId;
        Amount = amount;
        PaidAt = DateTime.UtcNow;
        Status = status;
    }
}
