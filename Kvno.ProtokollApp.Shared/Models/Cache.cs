namespace Kvno.ProtokollApp.Shared.Models;

public class Cache
{
    public required string Id { get; set; }
    public required byte[] Value { get; set; }
    public DateTimeOffset ExpiresAtTime { get; set; }
    public long? SlidingExpirationInSeconds { get; set; }
    public DateTimeOffset? AbsoluteExpiration { get; set; }
}
