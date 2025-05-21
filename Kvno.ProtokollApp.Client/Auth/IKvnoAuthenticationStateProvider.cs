namespace Kvno.ProtokollApp.Client.Auth;

public interface IKvnoAuthenticationStateProvider
{
    Task<AuthenticationState> GetAuthenticationStateAsync();
    void SignIn(string customReturnUrl = null);
}
