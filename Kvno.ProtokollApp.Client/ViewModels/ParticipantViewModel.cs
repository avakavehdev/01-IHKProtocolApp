using Kvno.ProtokollApp.Client.Pages.Dialog;
using Kvno.ProtokollApp.Client.Pages.Meetings;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.Extensions.Options;
using MudBlazor;

namespace Kvno.ProtokollApp.Client.ViewModels;

public class ParticipantViewModel
{
    private IDialogService _dialogService;
    private Guid _meetingID;
    public ParticipantViewModel(Guid meetingID, IDialogService dialogService)
    {
        _meetingID = meetingID;
        _dialogService = dialogService;
    }

    public List<Participant> DBParticipantsList = new List<Participant>();
    public Guid SelectedParticipantID;
    public List<MeetingParticipantRelation> MeetingParticipantsList = new List<MeetingParticipantRelation>();
    public List<MeetingParticipantRelation> SelectedMeetingParticipantsList = new List<MeetingParticipantRelation>();
    public string Name { get; set; }
    public string Family { get; set; }
    public string JobTitle { get; set; }

    public void AddMeetingParticipantRelation()
    {

        var p = DBParticipantsList.FirstOrDefault(r => r.ID == SelectedParticipantID);
        if(p != null)
        {
            MeetingParticipantsList.Add(new MeetingParticipantRelation
            {
                MeetingID = _meetingID,
                ParticipantID = SelectedParticipantID,
                Participant = p
            });
        }
    }
    public void SelectedMeetingParticipantRelationsChanged(HashSet<MeetingParticipantRelation> items)
    {
        SelectedMeetingParticipantsList = items.ToList();
    }
    public async Task RemoveMeetingParticipantRelation()
    {
        DeleteDialog.Message = "Do you want to Delete this Participant?";
        var options = new DialogOptions { ClassBackground = "my-custom-class" };
        _dialogService.Show<DeleteDialog>("", options);
        var dialog = await _dialogService.ShowAsync<DeleteDialog>("", options);
        var result = await dialog.Result;
        if(result.Canceled == false)
        {
            MeetingParticipantRelation MeetingParticipantRelation = SelectedMeetingParticipantsList[0];
            if(MeetingParticipantRelation != null)
            {
                MeetingParticipantsList.Remove(MeetingParticipantRelation);
                SelectedMeetingParticipantsList.Clear();
            }
        }
    }

}
