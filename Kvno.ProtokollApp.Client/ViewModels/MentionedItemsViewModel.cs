using Kvno.ProtokollApp.Client.Pages.Dialog;
using Kvno.ProtokollApp.Client.Pages.Meetings;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.Extensions.Options;
using MudBlazor;

namespace Kvno.ProtokollApp.Client.ViewModels;

public class MentionedItemViewModel
{
    private IDialogService _dialogService;
    private Guid _meetingID;
    public MentionedItemViewModel(Guid meetingID, IDialogService dialogService)
    {
        _meetingID = meetingID;
        _dialogService = dialogService;
    }

    public List<MentionedItem> MentionedItemsList = new List<MentionedItem>();
    public List<MentionedItem> SelectedMentionedItemsList = new List<MentionedItem>();
    public string Title { get; set; }
    public string Description { get; set; }
  
    public void AddMentionedItem()
    {
        MentionedItem newMentionedItem = new MentionedItem
        {
            ID = Guid.NewGuid(),
            Title = Title,
            Description = Description,
            MeetingID = _meetingID
        };
        MentionedItemsList.Add(newMentionedItem);
    }
    public void SelectedMentionedItemsChanged(HashSet<MentionedItem> items)
    {
        SelectedMentionedItemsList = items.ToList();
    }
    public async Task RemoveMentionedItem()
    {
        DeleteDialog.Message = "Do you want to Delete this mentionItem?";
        var options = new DialogOptions { ClassBackground = "my-custom-class" };
        var dialog = await _dialogService.ShowAsync<DeleteDialog>("", options);
        var result = await dialog.Result;
        if(result.Canceled == false)
        {
            MentionedItem mentionedItem = SelectedMentionedItemsList[0];
            if(mentionedItem != null)
            {
                MentionedItemsList.Remove(mentionedItem);
                SelectedMentionedItemsList.Clear();
            }
        }
    }
    public async Task EditMentionedItem()
    {
        MentionedItem mentionedItem = SelectedMentionedItemsList[0];
        if(mentionedItem != null)
        {
            EditMentionedItemDialog.ID = mentionedItem.ID;
            EditMentionedItemDialog.Title = mentionedItem.Title;
            EditMentionedItemDialog.Description = mentionedItem.Description;
            var options = new DialogOptions { ClassBackground = "my-custom-class" };
            var dialog = await _dialogService.ShowAsync<EditMentionedItemDialog>("", options);
            var result = await dialog.Result;
            if(result.Canceled == false)
            {
                MentionedItem updatedMentionedItem = MentionedItemsList.Where(r => r.ID == EditMentionedItemDialog.ID).FirstOrDefault();
                updatedMentionedItem.Title = EditMentionedItemDialog.Title;
                updatedMentionedItem.Description = EditMentionedItemDialog.Description;
            }
        
        }
   
    }
}
