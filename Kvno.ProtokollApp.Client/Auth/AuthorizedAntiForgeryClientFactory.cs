namespace Kvno.ProtokollApp.Client.Auth;

public class AuthorizedAntiForgeryClientFactory(IHttpClientFactory httpClientFactory, IJSRuntime jSRuntime) 
    : IAuthorizedAntiForgeryClientFactory
{
    public async Task<HttpClient> CreateClient(string clientName = "authorizedClient")
    {
        var token = await jSRuntime.InvokeAsync<string>("getAntiForgeryToken");

        var client = httpClientFactory.CreateClient(clientName);
        client.DefaultRequestHeaders.Add(AntiforgeryDefaults.Headername, token);

        return client;
    }
}
