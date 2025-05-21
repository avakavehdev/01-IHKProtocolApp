using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kvno.ProtokollApp.Shared.Models
{
    public class MentionedItem
    {
        [Key]
        public Guid ID { get; set; }
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        //-----------------------------------------------
        [ForeignKey(nameof(MeetingID))]     
        public Guid MeetingID { get; set; }
        public Meeting Meeting { get; set; }  //Har MentionedItem fght baraye ye Meeting'e 
        //-----------------------------------------------
    }
}
