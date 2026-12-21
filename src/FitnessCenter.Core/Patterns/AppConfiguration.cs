namespace FitnessCenter.Core.Patterns;

public interface IAppConfiguration
{
    string CenterName { get; }
    TimeSpan DefaultCacheDuration { get; }
    void Log(string message);
}

public sealed class AppConfiguration : IAppConfiguration
{
    public string CenterName { get; } = "EIU Fitness Center";
    public TimeSpan DefaultCacheDuration { get; } = TimeSpan.FromMinutes(5);

    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.UtcNow:O}] [{CenterName}] {message}");
    }
}
