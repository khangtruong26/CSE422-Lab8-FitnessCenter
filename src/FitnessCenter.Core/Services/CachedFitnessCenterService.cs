using System.Collections.Concurrent;
using FitnessCenter.Core.Domain;
using FitnessCenter.Core.Patterns;

namespace FitnessCenter.Core.Services;

public sealed class CachedFitnessCenterService : IFitnessCenterService
{
    private readonly IFitnessCenterService _inner;
    private readonly IAppConfiguration _config;
    private readonly ConcurrentDictionary<string, (DateTime ExpiresAt, IReadOnlyList<FitnessClass> Data)> _classCache = new();

    public CachedFitnessCenterService(IFitnessCenterService inner, IAppConfiguration config)
    {
        _inner = inner;
        _config = config;
    }

    public IReadOnlyList<FitnessClass> GetClasses(string? trainerName = null, DateTime? date = null)
    {
        string key = $"{trainerName?.Trim().ToLowerInvariant() ?? ""}|{date?.Date.ToString("yyyy-MM-dd") ?? ""}";
        if (_classCache.TryGetValue(key, out var entry) && entry.ExpiresAt > DateTime.UtcNow)
        {
            return entry.Data;
        }

        var result = _inner.GetClasses(trainerName, date);
        _classCache[key] = (DateTime.UtcNow.Add(_config.DefaultCacheDuration), result);
        return result;
    }

    public IReadOnlyList<Member> GetMembers(string? search = null) => _inner.GetMembers(search);
    public Member? GetMemberById(Guid id) => _inner.GetMemberById(id);
    public Member AddMember(string code, string fullName, string email, string phone, PlanType planType, int months)
        => _inner.AddMember(code, fullName, email, phone, planType, months);
    public void UpdateMember(Guid id, string fullName, string email, string phone, PlanType planType)
        => _inner.UpdateMember(id, fullName, email, phone, planType);
    public bool DeleteMember(Guid id) => _inner.DeleteMember(id);

    public FitnessClass? GetClassById(Guid id) => _inner.GetClassById(id);

    public FitnessClass AddClass(string title, Guid trainerId, string trainerName, DateTime startTime, DateTime endTime, int capacity)
    {
        _classCache.Clear();
        return _inner.AddClass(title, trainerId, trainerName, startTime, endTime, capacity);
    }

    public void UpdateClass(Guid id, string title, string trainerName, DateTime startTime, DateTime endTime, int capacity)
    {
        _classCache.Clear();
        _inner.UpdateClass(id, title, trainerName, startTime, endTime, capacity);
    }

    public bool DeleteClass(Guid id)
    {
        _classCache.Clear();
        return _inner.DeleteClass(id);
    }

    public void CancelClass(Guid classId, string reason)
    {
        _classCache.Clear();
        _inner.CancelClass(classId, reason);
    }

    public IReadOnlyList<BookingSummary> GetBookings() => _inner.GetBookings();
    public Booking BookClass(Guid memberId, Guid classId) => _inner.BookClass(memberId, classId);
    public void CancelBooking(Guid bookingId) => _inner.CancelBooking(bookingId);
}
