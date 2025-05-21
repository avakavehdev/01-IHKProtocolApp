using System.ComponentModel.DataAnnotations;

namespace Kvno.ProtokollApp.Shared.Models
{
    public class Participant
    {
        [Key]
        public Guid ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Family { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string FullName => Name + " " + Family;
        //--------------------------------
        public IEnumerable<Meeting> ProtocolWriterMeetings { get; set; }
        public IEnumerable<Meeting> LeaderMeetings { get; set; }
        public IEnumerable<MeetingParticipantRelation> MeetingParticipantRelation { get; set; }
        public IEnumerable<Meeting_Task_ParticipantRelation> Meeting_Task_ParticipantRelation { get; set; }
    }
}
