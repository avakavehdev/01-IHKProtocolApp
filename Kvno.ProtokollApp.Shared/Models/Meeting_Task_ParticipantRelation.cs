using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kvno.ProtokollApp.Shared.Models
{
    public class Meeting_Task_ParticipantRelation
    {
        [Key]
        public Guid ID { get; set; }
        //-----------------------------
        [ForeignKey(nameof(MeetingTaskID))]
        public Guid MeetingTaskID { get; set; }
        public MeetingTask MeetingTask { get; set; }
        //----------------------------
        
        [ForeignKey(nameof(ParticipantID))]
        public Guid ParticipantID { get; set; }
        public Participant Participant { get; set; }
    }
}
