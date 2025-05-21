using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Kvno.ProtokollApp.Shared.Models
{
    public class Meeting
    {
        [Key]
        public Guid ID { get; set; }
        public DateTime Date { get; set; }
        public DateTime ProtocolRegDate { get; set; }
        public Guid ProtocolWriterID { get; set; }
        public Participant ProtocolWriter { get; set; }
        public Guid MeetingLeaderID { get; set; }
        public Participant MeetingLeader { get; set; }

        [MaxLength(201)]
        [Required]
        public string Topic { get; set; } = string.Empty;
        [Required]
        public TimeSpan? StartTime { get; set; }
        [Required]
        public TimeSpan? EndTime { get; set; }
        //------------------------------------------
        public List<Problem> Problems { get; set; }
        //------------------------------------------
        [ForeignKey(nameof(LocationID))]

        [Required]
        public Guid LocationID { get; set; }
        public Location Location { get; set; }
        //------------------------------------------
        public List<MentionedItem> MentionedItems { get; set; }

        //------------------------------------------
        public List<MeetingTask> MeetingTasks { get; set; }
        //------------------------------------------
        public List<MeetingParticipantRelation> MeetingParticipantRelation { get; set; }
    }
}
