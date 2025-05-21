using Kvno.ProtokollApp.Client.Pages.Dialog;
using Kvno.ProtokollApp.Client.Pages.Meetings;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.Extensions.Options;
using MudBlazor;

namespace Kvno.ProtokollApp.Client.ViewModels;

public class ProblemsViewModel
{
    private IDialogService _dialogService;
    private Guid _meetingID;
    public ProblemsViewModel(Guid meetingID, IDialogService dialogService)
    {
        _meetingID = meetingID;
        _dialogService = dialogService;
    }

    public List<Problem> ProblemsList = new List<Problem>();
    public List<Problem> SelectedProblemsList = new List<Problem>();
    public string Title { get; set; }
    public string Description { get; set; }

    public void AddProblem()
    {
        Problem newProblem = new Problem
        {
            ID = Guid.NewGuid(),
            Title = Title,
            Description = Description,
            MeetingID = _meetingID
        };
        ProblemsList.Add(newProblem);
    }
    public void SelectedProblemsChanged(HashSet<Problem> items)
    {
        SelectedProblemsList = items.ToList();
    }
    public async Task RemoveProblem()
    {
        DeleteDialog.Message = "Do you want to Delete this problem?";
        var options = new DialogOptions { ClassBackground = "my-custom-class" };
        var dialog = await _dialogService.ShowAsync<DeleteDialog>("", options);
        var result = await dialog.Result;
        if(result.Canceled == false)
        {
            Problem Problem = SelectedProblemsList[0];
            if(Problem != null)
            {
                ProblemsList.Remove(Problem);
                SelectedProblemsList.Clear();
            }
        }
    }
    public async    Task EditProblem()
    {
        Problem Problem = SelectedProblemsList[0];
        if(Problem != null)
        {
            EditProblemDialog.ID = Problem.ID;
            EditProblemDialog.Title = Problem.Title;
            EditProblemDialog.Description = Problem.Description;
            var options = new DialogOptions { ClassBackground = "my-custom-class" };
            var dialog = await _dialogService.ShowAsync<EditProblemDialog>("", options);
            var result = await dialog.Result;
            if(result.Canceled == false)
            {
                Problem updatedProblem = ProblemsList.Where(r => r.ID == EditProblemDialog.ID).FirstOrDefault();
                updatedProblem.Title = EditProblemDialog.Title;
                updatedProblem.Description = EditProblemDialog.Description;
            }
        }
    }
}
