namespace Kvno.ProtokollApp.Security;

public class KvnoTicketStore(IDistributedCache cache) : ITicketStore
{
    private const string _keyPrefix = "__AUTHTICKETSTORE";

    public async Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var key = $"{_keyPrefix}_{Guid.NewGuid()}";
        await RenewAsync(key, ticket);
        return key;
    }

    public async Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        var options = new DistributedCacheEntryOptions();

        var expiresUtc = ticket.Properties.ExpiresUtc;
        if(expiresUtc.HasValue)
        {
            options.SetAbsoluteExpiration(expiresUtc.Value);
        }

        options.SetSlidingExpiration(TimeSpan.FromMinutes(ApiAuthDefaults.ExpireTimeSpanInMinutes));

        var value = TicketSerializer.Default.Serialize(ticket);

        await cache.SetAsync(key, value, options);
    }

    public async Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        var ticket = await cache.GetAsync(key);
        return ticket is not null ? TicketSerializer.Default.Deserialize(ticket) : null;
    }

    public async Task RemoveAsync(string key) => await cache.RemoveAsync(key);
}
