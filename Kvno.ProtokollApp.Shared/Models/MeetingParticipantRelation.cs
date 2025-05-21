using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kvno.ProtokollApp.Shared.Models
{
    public class MeetingParticipantRelation //Jadvale miani. Samte 1*1 injast. Samte 1*n ruye khode jadvalast.
    {
        [Key]
        public Guid ID { get; set; }
        //------------------------------------
        [ForeignKey(nameof(MeetingID))]
        public Guid MeetingID { get; set; }
        public Meeting Meeting { get; set; }
        //------------------------------------
        [ForeignKey(nameof(ParticipantID))]
        public Guid ParticipantID { get; set; }
        public Participant Participant { get; set; }
    }
}
