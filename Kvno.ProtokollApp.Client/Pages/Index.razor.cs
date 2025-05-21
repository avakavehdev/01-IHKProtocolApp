using System.Net.Http;
using Kvno.ProtokollApp.Client.StaticValues;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace Kvno.ProtokollApp.Client.Pages;

public partial class Index
{
    public string SearchString { get; set; }
    private IEnumerable<Meeting> Meetings = new List<Meeting>();
    protected override async Task OnInitializedAsync()
    {
      await  LoadMeetings();
    }
  private  async Task LoadMeetings()
    {
        string address = "api/Meeting/list";
        Meetings = await _httpClient.GetFromJsonAsync<List<Meeting>>(address);
    }
    public HashSet<Meeting> SelectedItems;
    public void SelectedItemsChanged(HashSet<Meeting> items)
    {
        SelectedItems = items;
    }
    public void EditSelectedItem()
    {
        // Construct the URL with query parameters
        string url = $"/meeting/create?param1={"1"}&param2={SelectedItems.FirstOrDefault().ID}";

        // Navigate to the desired Razor page with query parameters
        Navigation.NavigateTo(url);
    }
    public async void DeleteSelectedItem()
    {
        ///Show Dialogs
        HttpResponseMessage result = await _httpClient.DeleteAsync($"api/meeting/delete?id={SelectedItems.FirstOrDefault().ID}");
        if(result.StatusCode == HttpStatusCode.OK)
        {
            await LoadMeetings();
        }
        else
        {
            //await ShowAlert("Opps... Failure");
        }
    }
    private Func<Meeting, bool> _quickFilter => x =>
    {
        //Load EveryThing
        if(string.IsNullOrWhiteSpace(SearchString))
            return true;

        if(x.Topic.Contains(SearchString, StringComparison.CurrentCultureIgnoreCase))
            return true;

        if(x.Date.ToShortDateString().Contains(SearchString, StringComparison.CurrentCultureIgnoreCase))
            return true;

        if($"{x.ProtocolWriter.FullName} {x.MeetingLeader.FullName} {x.Location.Name}".Contains(SearchString, StringComparison.CurrentCultureIgnoreCase))
            return true;

        return false;
    };
}
