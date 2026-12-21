using FitnessCenter.Core.Domain;

namespace FitnessCenter.Core.Patterns;

public interface IClassNotificationObserver
{
    string ChannelName { get; }
    void Notify(Member member, FitnessClass fitnessClass, string message);
}

public sealed class EmailNotificationObserver : IClassNotificationObserver
{
    public string ChannelName => "Email";

    public void Notify(Member member, FitnessClass fitnessClass, string message)
    {
        Console.WriteLine($"[EMAIL -> {member.Email}] Class '{fitnessClass.Title}': {message}");
    }
}

public sealed class SmsNotificationObserver : IClassNotificationObserver
{
    public string ChannelName => "SMS";

    public void Notify(Member member, FitnessClass fitnessClass, string message)
    {
        Console.WriteLine($"[SMS -> {member.Phone}] Class '{fitnessClass.Title}': {message}");
    }
}

public sealed class PushNotificationObserver : IClassNotificationObserver
{
    public string ChannelName => "Push";

    public void Notify(Member member, FitnessClass fitnessClass, string message)
    {
        Console.WriteLine($"[PUSH -> {member.Code}] Class '{fitnessClass.Title}': {message}");
    }
}
