using Kvno.ProtokollApp.Client.Pages.Dialog;
using Kvno.ProtokollApp.Client.Pages.Meetings;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.Extensions.Options;
using MudBlazor;
using static MudBlazor.CategoryTypes;

namespace Kvno.ProtokollApp.Client.ViewModels;

public class MeetingTasksViewModel
{
    private IDialogService _dialogService;
    private Guid _meetingID;
    private List<Participant> _dbParticipants;
    public MeetingTasksViewModel(Guid meetingID, IDialogService dialogService, List<Participant> dbParticipants)
    {
        _meetingID = meetingID;
        _dialogService = dialogService;
        _dbParticipants = dbParticipants;
    }

    public List<MeetingTask> MeetingTasksList = new List<MeetingTask>();
    public List<MeetingTask> SelectedMeetingTasksList = new List<MeetingTask>();
    public List<Guid> SelectedParticipantIds = new List<Guid>();
    public Guid SelectedParticipantId;
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; } = DateTime.Now;
    public void DeleteParticipantFromSelectedTask()
    {
        if(SelectedTaskParticipantRelations.Count > 0)
        {
            Meeting_Task_ParticipantRelation _ParticipantRelation = SelectedTaskParticipantRelations.FirstOrDefault();
            SelectedMeetingTasksList.FirstOrDefault().Meeting_Task_ParticipantRelation.Remove(_ParticipantRelation);
            TaskParticipantRelations.Remove(_ParticipantRelation);
        }
    }
    public void AddParticipantToSelectedTask()
    {
        Participant newParticipant = _dbParticipants.FirstOrDefault(r => r.ID == SelectedParticipantId);
        if(newParticipant != null)
        {
            if(SelectedMeetingTasksList.Count > 0)
            {
                Meeting_Task_ParticipantRelation _ParticipantRelation = new Meeting_Task_ParticipantRelation()
                {
                    Participant = newParticipant,
                    ParticipantID = newParticipant.ID,
                    MeetingTaskID = SelectedMeetingTasksList.FirstOrDefault().ID
                };
                SelectedMeetingTasksList.FirstOrDefault().Meeting_Task_ParticipantRelation.Add(_ParticipantRelation);
                TaskParticipantRelations.Add(_ParticipantRelation);
            }
        }
    }
    public void AddMeetingTask()
    {
        //Meeting Task
        MeetingTask newMeetingTask = new MeetingTask
        {
            ID = Guid.NewGuid(),
            Title = Title,
            Description = Description,
            DueDate = DueDate,
            MeetingID = _meetingID
        };
        //Participant whom current task is assigned to 
        List<Meeting_Task_ParticipantRelation> lstP = new List<Meeting_Task_ParticipantRelation>();
        foreach(var id in SelectedParticipantIds)
        {
            var participant = _dbParticipants.FirstOrDefault(p => p.ID == id);
            if(participant != null)
            {
                lstP.Add(new Meeting_Task_ParticipantRelation
                {
                    ID = Guid.NewGuid(),
                    ParticipantID = participant.ID,
                    Participant = participant,
                    MeetingTaskID = newMeetingTask.ID
                });
            }
        }



        newMeetingTask.Meeting_Task_ParticipantRelation = lstP;
        MeetingTasksList.Add(newMeetingTask);
    }
    public void SelectedMeetingTasksChanged(HashSet<MeetingTask> items)
    {
        SelectedMeetingTasksList = items.ToList();
        TaskParticipantRelations = SelectedMeetingTasksList.FirstOrDefault().Meeting_Task_ParticipantRelation.ToList();

    }
    public async Task RemoveMeetingTask()
    {
        DeleteDialog.Message = "Do you want to Delete this MeetingTask?";
        var options = new DialogOptions { ClassBackground = "my-custom-class" };
        var dialog = await _dialogService.ShowAsync<DeleteDialog>("", options);
        var result = await dialog.Result;
        if(result.Canceled == false)
        {
            MeetingTask MeetingTask = SelectedMeetingTasksList[0];
            if(MeetingTask != null)
            {
                MeetingTasksList.Remove(MeetingTask);
                SelectedMeetingTasksList.Clear();
            }
        }
    }
    public async Task EditMeetingTask()
    {
        MeetingTask MeetingTask = SelectedMeetingTasksList[0];
        if(MeetingTask != null)
        {
            EditMeetingTaskDialog.ID = MeetingTask.ID;
            EditMeetingTaskDialog.Title = MeetingTask.Title;
            EditMeetingTaskDialog.Description = MeetingTask.Description;
            EditMeetingTaskDialog.DueDate = MeetingTask.DueDate;
            var options = new DialogOptions
            {
                NoHeader = true,
                MaxWidth = MaxWidth.Medium,
                FullWidth = true,
            };
            var dialog = await _dialogService.ShowAsync<EditMeetingTaskDialog>("", options);
            var result = await dialog.Result;
            if(result.Canceled == false)
            {
                MeetingTask updatedMeetingTask = MeetingTasksList.Where(r => r.ID == EditMeetingTaskDialog.ID).FirstOrDefault();
                updatedMeetingTask.Title = EditMeetingTaskDialog.Title;
                updatedMeetingTask.Description = EditMeetingTaskDialog.Description;
                updatedMeetingTask.DueDate = EditMeetingTaskDialog.DueDate.Value;
            }
        }
    }
    public List<Meeting_Task_ParticipantRelation> TaskParticipantRelations = new List<Meeting_Task_ParticipantRelation>();
    public List<Meeting_Task_ParticipantRelation> SelectedTaskParticipantRelations = new List<Meeting_Task_ParticipantRelation>();
    public void SelectedTaskParticipantRelationsChanged(HashSet<Meeting_Task_ParticipantRelation> items)
    {
        SelectedTaskParticipantRelations = items.ToList();
    }
    public void ToggleParticipant(object h, Guid participantId)
    {
        if(SelectedParticipantIds.Contains(participantId))
        {
            SelectedParticipantIds.Remove(participantId);
        }
        else
        {
            SelectedParticipantIds.Add(participantId);
        }
    }
}
