namespace Kvno.ProtokollApp.Client.Shared;

public partial class KvnoLogin
{
    [Inject]
    public NavigationManager NavMan { get; set; }

    [CascadingParameter]
    public Task<AuthenticationState> AuthenticationStateTask { get; set; }

    [Inject]
    public IConfiguration Configuration { get; set; }

    public string IntranetLink { get; private set; }
    public string IntranetText { get; private set; }
    public string IntranetIcon { get; private set; }
    public bool ShowIntranetLink { get; private set; }
    public string ManualLink { get; private set; }
    public string ManualText { get; private set; }
    public bool ShowManual { get; private set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(firstRender)
        {
            var authProvState = await AuthenticationStateTask;
            if(!authProvState.User.Identity.IsAuthenticated)
            {
                NavMan.NavigateTo(ApiAuthDefaults.LogInPath, true);
            }
        }
    }

    protected override Task OnInitializedAsync()
    {
        IntranetLink = Configuration["Links:Intranet:Url"] ?? string.Empty;
        IntranetText = Configuration["Links:Intranet:Text"] ?? string.Empty;
        IntranetIcon = Configuration["Links:Intranet:Favicon"] ?? string.Empty;
        ShowIntranetLink = Configuration.GetValue<bool>("Links:Intranet:Visible");

        ManualLink = Configuration["Links:Manual:Url"] ?? string.Empty;
        ManualText = Configuration["Links:Manual:Text"] ?? string.Empty;
        ShowManual = Configuration.GetValue<bool>("Links:Manual:Visible");

        return base.OnInitializedAsync();
    }
}
