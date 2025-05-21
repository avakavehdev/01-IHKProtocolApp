using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kvno.ProtokollApp.BL.Contracts;
public interface IMeetingLogic
{
    Task<List<Meeting>> GetMeetings();
    Task<Meeting?> FindMeeting(Guid id);
    Task<bool> EditMeetingAsync(Meeting meeting);   
    Task<bool> AddMeeting(Meeting meeting);
    Task<bool> DeleteMeeting(Guid id);  

}
