namespace Kvno.ProtokollApp.Shared.Provider;

public class DefaultDateTimeProvider : DateTimeProvider
{
    private DefaultDateTimeProvider() { }

    public override DateTime UtcNow => DateTime.UtcNow;

    public static DefaultDateTimeProvider Instance { get; } = new();

    public override DateTime Now => DateTime.Now;
}
