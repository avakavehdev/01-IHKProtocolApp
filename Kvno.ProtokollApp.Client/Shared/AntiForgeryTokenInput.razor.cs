namespace Kvno.ProtokollApp.Client.Shared;

public partial class AntiForgeryTokenInput
{
    [Inject]
    public IJSRuntime JSRuntime { get; set; }

    private string _token = "";

    protected override async Task OnInitializedAsync()
        => _token = await JSRuntime.InvokeAsync<string>("getAntiForgeryToken");

    public string GetToken() => _token;
}
