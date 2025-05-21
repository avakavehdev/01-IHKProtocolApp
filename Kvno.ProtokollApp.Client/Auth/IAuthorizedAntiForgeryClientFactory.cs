namespace Kvno.ProtokollApp.Client.Auth;

public interface IAuthorizedAntiForgeryClientFactory
{
    Task<HttpClient> CreateClient(string clientName = "authorizedClient");
}
