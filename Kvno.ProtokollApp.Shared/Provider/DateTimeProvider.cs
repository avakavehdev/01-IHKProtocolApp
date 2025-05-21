namespace Kvno.ProtokollApp.Shared.Provider;

public abstract class DateTimeProvider
{
    public static DateTimeProvider Current { get; set; } = DefaultDateTimeProvider.Instance;

    public abstract DateTime UtcNow { get; }

    public abstract DateTime Now { get; }

    public static void ResetToDefault() => Current = DefaultDateTimeProvider.Instance;
}
