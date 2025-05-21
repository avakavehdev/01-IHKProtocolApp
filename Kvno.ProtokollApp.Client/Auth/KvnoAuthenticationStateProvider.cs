namespace Kvno.ProtokollApp.Client.Auth;

public class KvnoAuthenticationStateProvider(NavigationManager navigation, HttpClient client, ILogger<KvnoAuthenticationStateProvider> logger) 
    : AuthenticationStateProvider, IKvnoAuthenticationStateProvider
{
    private static readonly TimeSpan _userCacheRefreshInterval = TimeSpan.FromSeconds(60);
    private DateTimeOffset _userLastCheck = DateTimeOffset.FromUnixTimeSeconds(0);
    private ClaimsPrincipal _cachedUser = new(new ClaimsIdentity());

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        => new AuthenticationState(await GetUser(true));

    public void SignIn(string customReturnUrl = null)
    {
        var returnUrl = customReturnUrl != null ? navigation.ToAbsoluteUri(customReturnUrl).ToString() : null;
        var encodedReturnUrl = Uri.EscapeDataString(returnUrl ?? navigation.Uri);
        var logInUrl = navigation.ToAbsoluteUri($"{ApiAuthDefaults.LogInPath}?returnUrl={encodedReturnUrl}");
        navigation.NavigateTo(logInUrl.ToString(), true);
    }

    private async ValueTask<ClaimsPrincipal> GetUser(bool useCache = false)
    {
        var now = DateTimeOffset.Now;
        if((_cachedUser.Identity?.IsAuthenticated ?? false) 
            && useCache && now < _userLastCheck + _userCacheRefreshInterval)
        {
            logger.LogDebug("Taking user from cache");
            return _cachedUser;
        }

        logger.LogDebug("Fetching user");
        _cachedUser = await FetchUser();
        _userLastCheck = now;

        return _cachedUser;
    }

    private async Task<ClaimsPrincipal> FetchUser()
    {
        User user = null;

        try
        {
            user = await client.GetFromJsonAsync<User>(ApiAuthDefaults.UserPath);
        }
        catch(Exception e)
        {
            logger.LogWarning(e, "Fetching user failed.");
        }

        if(user == null || !user.IsAuthenticated)
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var identity = new ClaimsIdentity(
                nameof(KvnoAuthenticationStateProvider),
                user.NameClaimType,
                user.RoleClaimType);

        if(user.Claims != null)
        {
            identity.AddClaims(user.Claims.Select(x => new Claim(x.Type, x.Value)));
        }

        return new ClaimsPrincipal(identity);
    }
}
