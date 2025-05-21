namespace Kvno.ProtokollApp.Client.Auth;

public class AuthorizedHandler(KvnoAuthenticationStateProvider authenticationStateProvider) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var responseMessage = !(authState.User.Identity?.IsAuthenticated ?? true)
            ? new HttpResponseMessage(HttpStatusCode.Unauthorized)
            : await base.SendAsync(request, cancellationToken);

        if(responseMessage.StatusCode == HttpStatusCode.Unauthorized)
        {
            authenticationStateProvider.SignIn();
        }

        return responseMessage;
    }
}
