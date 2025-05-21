namespace Kvno.ProtokollApp.Client.Shared;

public partial class KvnoFrame
{
    [Inject]
    public HttpClient HttpClient { get; set; }

    public string Version { get; set; } = "1.0.0.0";

    protected async override Task OnInitializedAsync() { 
        //Version = await HttpClient.GetStringAsync("api/version");
    }
}
