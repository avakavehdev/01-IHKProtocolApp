using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kvno.ProtokollApp.Shared.Models
{
    public class MeetingTask
    {

        [Key]
        public Guid ID { get; set; }
        [MaxLength(300)] 
        public DateTime DueDate { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        //----------------------------------
        [ForeignKey(nameof(MeetingID))]
        public Guid MeetingID { get; set; }
        public Meeting Meeting { get; set; }
        //----------------------------------
        public List<Meeting_Task_ParticipantRelation> Meeting_Task_ParticipantRelation { get; set; }
    }
}
