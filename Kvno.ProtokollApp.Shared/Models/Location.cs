using System.ComponentModel.DataAnnotations;

namespace Kvno.ProtokollApp.Shared.Models;

public class Location
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public IEnumerable<Meeting> Meetings { get; set; }
}
