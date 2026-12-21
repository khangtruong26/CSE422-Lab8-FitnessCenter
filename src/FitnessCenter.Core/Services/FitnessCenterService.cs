using FitnessCenter.Core.Domain;
using FitnessCenter.Core.Patterns;
using FitnessCenter.Core.Repositories;

namespace FitnessCenter.Core.Services;

public sealed class FitnessCenterService : IFitnessCenterService
{
    private readonly IRepository<Member> _memberRepo;
    private readonly IRepository<FitnessClass> _classRepo;
    private readonly IRepository<Booking> _bookingRepo;
    private readonly IRepository<Payment> _paymentRepo;
    private readonly IMembershipPlanFactory _planFactory;
    private readonly IFeeCalculationStrategy _feeStrategy;
    private readonly IEnumerable<IClassNotificationObserver> _observers;
    private readonly IAppConfiguration _config;

    public FitnessCenterService(
        IRepository<Member> memberRepo,
        IRepository<FitnessClass> classRepo,
        IRepository<Booking> bookingRepo,
        IRepository<Payment> paymentRepo,
        IMembershipPlanFactory planFactory,
        IFeeCalculationStrategy feeStrategy,
        IEnumerable<IClassNotificationObserver> observers,
        IAppConfiguration config)
    {
        _memberRepo = memberRepo;
        _classRepo = classRepo;
        _bookingRepo = bookingRepo;
        _paymentRepo = paymentRepo;
        _planFactory = planFactory;
        _feeStrategy = feeStrategy;
        _observers = observers;
        _config = config;
    }

    public IReadOnlyList<Member> GetMembers(string? search = null)
    {
        var all = _memberRepo.GetAll();
        if (string.IsNullOrWhiteSpace(search))
            return all;

        var term = search.Trim();
        return all
            .Where(m => m.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                     || m.Code.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public Member? GetMemberById(Guid id) => _memberRepo.GetById(id);

    public Member AddMember(string code, string fullName, string email, string phone, PlanType planType, int months)
    {
        if (months <= 0)
            throw new ArgumentOutOfRangeException(nameof(months), "Duration must be at least 1 month.");

        if (_memberRepo.GetAll().Any(m => m.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Member code '{code}' already exists.");

        var plan = _planFactory.CreatePlan(planType);
        var start = DateTime.UtcNow.Date;
        var end = start.AddMonths(months);
        var member = new Member(code, fullName, email, phone, plan, start, end);
        _memberRepo.Add(member);

        var fee = _feeStrategy.CalculateTotalFee(plan, months);
        _paymentRepo.Add(new Payment(member.Id, fee, PaymentStatus.Completed));
        _config.Log($"Added member {member.Code} ({plan.Name}, {months} months, fee: {fee:N0} VND).");

        return member;
    }

    public void UpdateMember(Guid id, string fullName, string email, string phone, PlanType planType)
    {
        var member = _memberRepo.GetById(id) ?? throw new KeyNotFoundException("Member not found.");
        member.FullName = fullName;
        member.Email = email;
        member.Phone = phone;
        member.Plan = _planFactory.CreatePlan(planType);
        _memberRepo.Update(member);
    }

    public bool DeleteMember(Guid id) => _memberRepo.Delete(id);

    public IReadOnlyList<FitnessClass> GetClasses(string? trainerName = null, DateTime? date = null)
    {
        IEnumerable<FitnessClass> query = _classRepo.GetAll();
        if (!string.IsNullOrWhiteSpace(trainerName))
        {
            var term = trainerName.Trim();
            query = query.Where(c => c.TrainerName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (date.HasValue)
        {
            var targetDate = date.Value.Date;
            query = query.Where(c => c.StartTime.Date == targetDate);
        }

        return query.OrderBy(c => c.StartTime).ToList().AsReadOnly();
    }

    public FitnessClass? GetClassById(Guid id) => _classRepo.GetById(id);

    public FitnessClass AddClass(string title, Guid trainerId, string trainerName, DateTime startTime, DateTime endTime, int capacity)
    {
        var fitnessClass = new FitnessClass(title, trainerId, trainerName, startTime, endTime, capacity);
        fitnessClass.ClassCancelled += OnClassCancelled;
        _classRepo.Add(fitnessClass);
        _config.Log($"Created class '{fitnessClass.Title}' at {fitnessClass.StartTime:g}.");
        return fitnessClass;
    }

    public void UpdateClass(Guid id, string title, string trainerName, DateTime startTime, DateTime endTime, int capacity)
    {
        var fitnessClass = _classRepo.GetById(id) ?? throw new KeyNotFoundException("Class not found.");
        if (endTime <= startTime)
            throw new ArgumentException("End time must be after start time.");

        fitnessClass.Title = title.Trim();
        fitnessClass.TrainerName = trainerName.Trim();
        fitnessClass.StartTime = startTime;
        fitnessClass.EndTime = endTime;
        fitnessClass.Capacity = capacity;
        _classRepo.Update(fitnessClass);
    }

    public bool DeleteClass(Guid id) => _classRepo.Delete(id);

    public void CancelClass(Guid classId, string reason)
    {
        var fitnessClass = _classRepo.GetById(classId) ?? throw new KeyNotFoundException("Class not found.");
        if (fitnessClass.IsCancelled) return;

        var activeBookings = _bookingRepo.GetAll()
            .Where(b => b.ClassId == classId && b.Status == BookingStatus.Confirmed)
            .ToList();

        var affectedMembers = new List<Member>();
        foreach (var booking in activeBookings)
        {
            booking.Status = BookingStatus.CancelledByClass;
            _bookingRepo.Update(booking);
            var member = _memberRepo.GetById(booking.MemberId);
            if (member is not null)
            {
                affectedMembers.Add(member);
            }
        }

        fitnessClass.Cancel(affectedMembers.AsReadOnly(), reason);
        _classRepo.Update(fitnessClass);
        _config.Log($"Cancelled class '{fitnessClass.Title}': {reason}");
    }

    public IReadOnlyList<BookingSummary> GetBookings()
    {
        var members = _memberRepo.GetAll().ToDictionary(m => m.Id);
        var classes = _classRepo.GetAll().ToDictionary(c => c.Id);

        return _bookingRepo.GetAll()
            .OrderByDescending(b => b.CreatedAt)
            .Select(b =>
            {
                members.TryGetValue(b.MemberId, out var m);
                classes.TryGetValue(b.ClassId, out var c);
                return new BookingSummary(
                    b.Id,
                    m?.Code ?? "N/A",
                    m?.FullName ?? "Unknown",
                    c?.Title ?? "Unknown",
                    c?.StartTime ?? DateTime.MinValue,
                    c?.EndTime ?? DateTime.MinValue,
                    b.Status.ToString());
            })
            .ToList()
            .AsReadOnly();
    }

    public Booking BookClass(Guid memberId, Guid classId)
    {
        var member = _memberRepo.GetById(memberId) ?? throw new KeyNotFoundException("Member not found.");
        var targetClass = _classRepo.GetById(classId) ?? throw new KeyNotFoundException("Class not found.");

        if (targetClass.IsCancelled)
            throw new InvalidOperationException("Cannot book a cancelled class.");

        if (!member.IsMembershipActive(DateTime.UtcNow))
            throw new InvalidOperationException("Member's membership is not active.");

        var allBookings = _bookingRepo.GetAll();

        int classBookedCount = allBookings.Count(b => b.ClassId == classId && b.Status == BookingStatus.Confirmed);
        if (classBookedCount >= targetClass.Capacity)
            throw new InvalidOperationException("Class is full.");

        var now = DateTime.UtcNow;
        int memberMonthBookings = allBookings.Count(b =>
        {
            if (b.MemberId != memberId || !b.CountsTowardPlanLimit) return false;
            var cls = _classRepo.GetById(b.ClassId);
            return cls is not null && cls.StartTime.Year == now.Year && cls.StartTime.Month == now.Month;
        });

        if (!member.Plan.CanBookMoreClasses(memberMonthBookings))
            throw new InvalidOperationException($"Plan limit reached ({member.Plan.MaxClassesPerMonth} classes/month).");

        bool hasOverlap = allBookings.Any(b =>
        {
            if (b.MemberId != memberId || b.Status != BookingStatus.Confirmed) return false;
            var existingClass = _classRepo.GetById(b.ClassId);
            return existingClass is not null && existingClass.OverlapsWith(targetClass);
        });

        if (hasOverlap)
            throw new InvalidOperationException("Class time overlaps with another active booking.");

        var booking = new Booking(memberId, classId);
        _bookingRepo.Add(booking);
        _config.Log($"Member {member.Code} booked class '{targetClass.Title}'.");
        return booking;
    }

    public void CancelBooking(Guid bookingId)
    {
        var booking = _bookingRepo.GetById(bookingId) ?? throw new KeyNotFoundException("Booking not found.");
        if (booking.Status != BookingStatus.Confirmed) return;
        booking.Status = BookingStatus.CancelledByMember;
        _bookingRepo.Update(booking);
    }

    private void OnClassCancelled(object? sender, ClassCancelledEventArgs e)
    {
        foreach (var member in e.AffectedMembers)
        {
            foreach (var observer in _observers)
            {
                observer.Notify(member, e.FitnessClass, $"Class cancelled: {e.Reason}");
            }
        }
    }
}
