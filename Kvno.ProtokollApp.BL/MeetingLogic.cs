using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kvno.ProtokollApp.DL.Database;
using Kvno.ProtokollApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Kvno.ProtokollApp.BL;
public class MeetingLogic : IMeetingLogic
{
    private Context _context;
    public MeetingLogic(Context context)
    {
        _context = context;
    }
    public async Task<bool> DeleteMeeting(Guid id)
    {
        try
        {
            Meeting? itemToDelete = await _context.Meetings.FirstOrDefaultAsync(r => r.ID == id);
            _context.Meetings.Remove(itemToDelete);
            await _context.SaveChangesAsync();
            return true;
        }
        catch(Exception ex)
        {
            return false;
        }
    }
    public async Task<bool> AddMeeting(Meeting meeting)
    {
        try
        {
            _context.Add(meeting);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
    public async Task<Meeting?> FindMeeting(Guid id)
    {
        Meeting? m = await _context.Meetings
             .Where(r => r.ID == id)
             .Include(t => t.Location)
             .Include(t => t.ProtocolWriter)
             .Include(t => t.MeetingLeader)
             .Include(r => r.Problems)
             .Include(r => r.MentionedItems)
             .Include(r => r.MeetingTasks)
                 .ThenInclude(r => r.Meeting_Task_ParticipantRelation)
                     .ThenInclude(r => r.Participant)
             .Include(r => r.MeetingParticipantRelation)
                 .ThenInclude(r => r.Participant)
                 .AsNoTracking()
             .FirstOrDefaultAsync();
        return m;
    }
    public async Task<List<Meeting>> GetMeetings()
    {
        List<Meeting> x = await _context.Meetings
            .Include(r => r.Location).Include(r => r.MeetingLeader).Include(r => r.ProtocolWriter).ToListAsync();
        return x;
    }
    public async Task<bool> EditMeetingAsync(Meeting editedMeeting)
    {
        try
        {
            // Step 1: Retrieve the original meeting entity from the database
            var meetingToEdit = await FindMeeting(editedMeeting.ID);
            if(meetingToEdit == null)
                return false;
            // Step 2: Update scalar properties
            meetingToEdit.Topic = editedMeeting.Topic;
            meetingToEdit.LocationID = editedMeeting.LocationID;
            meetingToEdit.ProtocolWriterID = editedMeeting.ProtocolWriterID;
            meetingToEdit.MeetingLeaderID = editedMeeting.MeetingLeaderID;
            meetingToEdit.Date = editedMeeting.Date;
            meetingToEdit.ProtocolRegDate = editedMeeting.ProtocolRegDate;
            // Update other scalar properties...
            EditMeetingRelations editMeetingRelations = new EditMeetingRelations(_context, meetingToEdit);
            editMeetingRelations.EditMeetingProblems(editedMeeting.Problems, meetingToEdit.Problems, editedMeeting.Problems.Select(r => r.ID).ToList(), meetingToEdit.Problems.Select(r => r.ID).ToList());
            editMeetingRelations.EditMeetingMentionedItems(editedMeeting.MentionedItems, meetingToEdit.MentionedItems, editedMeeting.MentionedItems.Select(r => r.ID).ToList(), meetingToEdit.MentionedItems.Select(r => r.ID).ToList());
            editMeetingRelations.EditMeetingParticipants(editedMeeting.MeetingParticipantRelation, meetingToEdit.MeetingParticipantRelation, editedMeeting.MeetingParticipantRelation.Select(r => r.ID).ToList(), meetingToEdit.MeetingParticipantRelation.Select(r => r.ID).ToList());
            editMeetingRelations.EditMeetingTasks(editedMeeting.MeetingTasks, meetingToEdit.MeetingTasks, editedMeeting.MeetingTasks.Select(r => r.ID).ToList(), meetingToEdit.MeetingTasks.Select(r => r.ID).ToList());
            _context.Entry(meetingToEdit).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return true;
        }
        catch(Exception ex)
        {
            return false;
        }
    }
    public class EditMeetingRelations
    {
        private Context _context;
        private Meeting _meetingToEdit;
        public EditMeetingRelations(Context context, Meeting meetingToEdit)
        {
            _context = context;
            _meetingToEdit = meetingToEdit;
        }
        public void EditMeetingParticipants(List<MeetingParticipantRelation> meetingParticipantRelations, List<MeetingParticipantRelation> dbMeetingParticipantRelations, List<Guid> IDs, List<Guid> dbIDs)
        {
            List<MeetingParticipantRelation> newMeetingParticipantRelations = meetingParticipantRelations.Where(r => !dbIDs.Contains(r.ID)).ToList();
            foreach(var meetingParticipantRelation in newMeetingParticipantRelations)
            {
                _meetingToEdit.MeetingParticipantRelation.Add(meetingParticipantRelation);
                _context.Entry(meetingParticipantRelation).State = EntityState.Added;
            }

            List<MeetingParticipantRelation> meetingParticipantRelationsToDelete = dbMeetingParticipantRelations.Where(r => !IDs.Contains(r.ID)).ToList();
            foreach(var meetingParticipantRelation in meetingParticipantRelationsToDelete)
                _context.Entry(meetingParticipantRelation).State = EntityState.Deleted;

        }
        public void EditMeetingMentionedItems(List<MentionedItem> mentionedItems, List<MentionedItem> dbMentionedItems, List<Guid> IDs, List<Guid> dbIDs)
        {
            List<MentionedItem> newMentionedItems = mentionedItems.Where(r => !dbIDs.Contains(r.ID)).ToList();
            foreach(var mentionedItem in newMentionedItems)
            {
                _meetingToEdit.MentionedItems.Add(mentionedItem);
                _context.Entry(mentionedItem).State = EntityState.Added;
            }
            List<MentionedItem> mentionedItemsToEdit = mentionedItems.Where(r => dbIDs.Contains(r.ID)).ToList();
            foreach(var mentionedItem in mentionedItemsToEdit)
                _context.Entry(mentionedItem).State = EntityState.Modified;

            List<MentionedItem> mentionedItemsToDelete = dbMentionedItems.Where(r => !IDs.Contains(r.ID)).ToList();
            foreach(var mentionedItem in mentionedItemsToDelete)
                _context.Entry(mentionedItem).State = EntityState.Deleted;

        }
        public void EditMeetingProblems(List<Problem> problems, List<Problem> dbProblems, List<Guid> IDs, List<Guid> dbIDs)
        {
            List<Problem> newProblems = problems.Where(r => !dbIDs.Contains(r.ID)).ToList();
            foreach(var problem in newProblems)
            {
                _meetingToEdit.Problems.Add(problem);
                _context.Entry(problem).State = EntityState.Added;
            }
            List<Problem> problemsToEdit = problems.Where(r => dbIDs.Contains(r.ID)).ToList();
            foreach(var problem in problemsToEdit)
                _context.Entry(problem).State = EntityState.Modified;

            List<Problem> problemsToDelete = dbProblems.Where(r => !IDs.Contains(r.ID)).ToList();
            foreach(var problem in problemsToDelete)
                _context.Entry(problem).State = EntityState.Deleted;

        }
        public void EditMeetingTasks(List<MeetingTask> editedTasks, List<MeetingTask> dbTasks, List<Guid> IDs, List<Guid> dbIDs)
        {
            //New Meeting Tasks
            List<MeetingTask> newTasks = editedTasks.Where(r => !dbIDs.Contains(r.ID)).ToList();
            foreach(var meetingTask in newTasks)
            {
                _meetingToEdit.MeetingTasks.Add(meetingTask);
                _context.Entry(meetingTask).State = EntityState.Added;
            }

            //Meeting tasks to edit
            List<MeetingTask> tasksToEdit = editedTasks.Where(r => dbIDs.Contains(r.ID)).ToList();
            foreach(var currentTask in tasksToEdit)
            {
                _context.Entry(currentTask).State = EntityState.Modified;

                // Edit Current Meeting Task Participants
                MeetingTask dbTask = dbTasks.FirstOrDefault(r => r.ID == currentTask.ID);
                EditTaskParticipants(currentTask, currentTask.Meeting_Task_ParticipantRelation, dbTask.Meeting_Task_ParticipantRelation,
                    currentTask.Meeting_Task_ParticipantRelation.Select(r => r.ID).ToList(), dbTask.Meeting_Task_ParticipantRelation.Select(r => r.ID).ToList());
                //End Edit Current Meeting Task Participants

            }

            //Meeting tasks to delete
            List<MeetingTask> meetingTasksToDelete = dbTasks.Where(r => !IDs.Contains(r.ID)).ToList();
            foreach(var meetingTask in meetingTasksToDelete)
                _context.Entry(meetingTask).State = EntityState.Deleted;

        }
        public void EditTaskParticipants(MeetingTask meetingTask, List<Meeting_Task_ParticipantRelation> taskParticipants, List<Meeting_Task_ParticipantRelation> dbTaskParticipants, List<Guid> IDs, List<Guid> dbIDs)
        {

            //new participants
            List<Meeting_Task_ParticipantRelation> newMeeting_Task_ParticipantRelations = taskParticipants.Where(r => !dbIDs.Contains(r.ID)).ToList();
            foreach(var taskParticipant in newMeeting_Task_ParticipantRelations)
            {
                meetingTask.Meeting_Task_ParticipantRelation.Add(taskParticipant);
                _context.Entry(taskParticipant).State = EntityState.Added;
            }
            // participants to delete
            List<Meeting_Task_ParticipantRelation> taskParticipantsToDelete = dbTaskParticipants.Where(r => !IDs.Contains(r.ID)).ToList();
            foreach(var taskParticipant in taskParticipantsToDelete)
                _context.Entry(taskParticipant).State = EntityState.Deleted;
        }
    }
}
