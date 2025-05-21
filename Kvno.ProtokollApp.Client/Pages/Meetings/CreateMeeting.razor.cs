using Kvno.ProtokollApp.Shared.Models;
using Kvno.ProtokollApp.Client.ViewModels;
using Kvno.ProtokollApp.Client.Pages.Dialog;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Text.Json;
using System.Text;
using Azure;
namespace Kvno.ProtokollApp.Client.Pages.Meetings;

public partial class CreateMeeting
{
    public Meeting MeetingInstance = new Meeting()
    {
        ID = Guid.NewGuid(),
        Date = DateTime.UtcNow
    };
    public string Message;
    private MentionedItemViewModel mentionedItemViewModel;
    private ProblemsViewModel problemViewModel;
    private ParticipantViewModel participantViewModel;
    private MeetingTasksViewModel meetingTaskViewModel;
    private Guid meetingIdToEdit;
    public bool IsEditing = false;

    protected override async Task OnInitializedAsync()
    {
        mentionedItemViewModel = new MentionedItemViewModel(MeetingInstance.ID, DialogService);
        problemViewModel = new ProblemsViewModel(MeetingInstance.ID, DialogService);
        participantViewModel = new ParticipantViewModel(MeetingInstance.ID, DialogService);

        Locations = await _httpClient.GetFromJsonAsync<List<Location>>("api/Location/list");
        participantViewModel.DBParticipantsList = await _httpClient.GetFromJsonAsync<List<Participant>>("api/Participant/list");
        meetingTaskViewModel = new MeetingTasksViewModel(MeetingInstance.ID, DialogService, participantViewModel.DBParticipantsList);


        // Extract query parameters from the URL
        var uri = new Uri(Navigation.Uri);
        var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);

        // Retrieve data from query parameters
        string _editMode = queryParams["param1"];
        string _id = queryParams["param2"];
        //If its Edit Request
        if(_editMode == "1")
        {
            meetingIdToEdit = Guid.Parse(_id);
            IsEditing = true;
            Meeting dbMeeting = await _httpClient.GetFromJsonAsync<Meeting>($"api/meeting/find?id={meetingIdToEdit}");
            MeetingInstance = dbMeeting;
            problemViewModel.ProblemsList = dbMeeting.Problems.ToList();
            mentionedItemViewModel.MentionedItemsList = dbMeeting.MentionedItems.ToList();
            participantViewModel.MeetingParticipantsList = dbMeeting.MeetingParticipantRelation.ToList();
            meetingTaskViewModel.MeetingTasksList = dbMeeting.MeetingTasks.ToList();
        }
    }

    public List<Location> Locations = new List<Location>();
    private async Task SaveMeeting()
    {
        MeetingInstance.Problems = problemViewModel.ProblemsList;
        MeetingInstance.MentionedItems = mentionedItemViewModel.MentionedItemsList;
        foreach(var item in meetingTaskViewModel.MeetingTasksList)
        {
            foreach(var r in item.Meeting_Task_ParticipantRelation)
            {
                r.Participant = null;
            }
        }
        if(IsEditing == false)
            foreach(var item in participantViewModel.MeetingParticipantsList)
            {
                item.Participant = null;
            }

        MeetingInstance.MeetingTasks = meetingTaskViewModel.MeetingTasksList;
        MeetingInstance.MeetingParticipantRelation = participantViewModel.MeetingParticipantsList;
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };

        string jsonString = System.Text.Json.JsonSerializer.Serialize(MeetingInstance, options);
        HttpContent httpContent = new StringContent(jsonString, Encoding.UTF8, "application/json");
        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Forbidden);
        if(IsEditing)
            response = await _httpClient.PutAsync("api/meeting/edit", httpContent);
        else
        {
            if(problemViewModel.ProblemsList.Count == 0 ||
                mentionedItemViewModel.MentionedItemsList.Count == 0 ||
                participantViewModel.MeetingParticipantsList.Count == 0 ||
                meetingTaskViewModel.MeetingTasksList.Count == 0)
            {
                Message = "Don't leave anything empty";
                return;
            }
            response = await _httpClient.PostAsync("api/meeting/add", httpContent);
        }
        if(response.IsSuccessStatusCode)
        {
            Navigation.NavigateTo("/");
        }
        else
        {
            // Handle error
        }
    }
}
