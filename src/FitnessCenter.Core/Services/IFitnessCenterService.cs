using FitnessCenter.Core.Domain;

namespace FitnessCenter.Core.Services;

public interface IFitnessCenterService
{
    IReadOnlyList<Member> GetMembers(string? search = null);
    Member? GetMemberById(Guid id);
    Member AddMember(string code, string fullName, string email, string phone, PlanType planType, int months);
    void UpdateMember(Guid id, string fullName, string email, string phone, PlanType planType);
    bool DeleteMember(Guid id);

    IReadOnlyList<FitnessClass> GetClasses(string? trainerName = null, DateTime? date = null);
    FitnessClass? GetClassById(Guid id);
    FitnessClass AddClass(string title, Guid trainerId, string trainerName, DateTime startTime, DateTime endTime, int capacity);
    void UpdateClass(Guid id, string title, string trainerName, DateTime startTime, DateTime endTime, int capacity);
    bool DeleteClass(Guid id);
    void CancelClass(Guid classId, string reason);

    IReadOnlyList<BookingSummary> GetBookings();
    Booking BookClass(Guid memberId, Guid classId);
    void CancelBooking(Guid bookingId);
}
