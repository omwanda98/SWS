using System.ComponentModel.DataAnnotations;

namespace sws.Models;

public class Unit
{
    [Key]
    public int UnitID { get; set; }

    [Required]
    public string UnitName { get; set; } = string.Empty;

    public ICollection<Soldier> Soldiers { get; set; } = new List<Soldier>();
}