namespace Kvno.ProtokollApp.Client.Pages;

public partial class UserInfos
{
    [Inject]
    public ICurrentUserLogic CurrentUserLogic { get; set; }

    [Inject]
    public IAuthorizedAntiForgeryClientFactory AuthorizedAntiForgeryClientFactory { get; set; }

    public User LoggedUser { get; set; }

    public string Roles { get; set; }

    protected override async Task OnInitializedAsync()
    {
        //// how to get user:
        //LoggedUser = CurrentUserLogic.GetCurrentUser();

        //foreach(var role in LoggedUser.UserRoles)
        //{
        //    Roles += role.ToString() + ", ";
        //}

        //Roles = Roles.Trim().TrimEnd(',');

        //await Task.Delay(1);

        // how to call api
        //var client = await AuthorizedAntiForgeryClientFactory.CreateClient("authorizedClient");
        //var apiData = await client.GetFromJsonAsync<string[]>("api/Direct");
        //StateHasChanged();

        //var test = new Direct() { Text = "test" };
        //var result = await client.PostAsJsonAsync("api/Direct", test);

        //string s;
        //if(result.IsSuccessStatusCode)
        //{
        //    s = (await result.Content.ReadFromJsonAsync<Direct>()).Text;
        //}
        //else
        //{
        //    s = "testresult: FAILED";
        //}
    }
}
