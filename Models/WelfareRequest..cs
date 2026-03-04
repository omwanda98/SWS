using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using sws.Models;

namespace sws.Models;

public class WelfareRequest
{
    [Key]
    public int RequestID { get; set; }

    [Required]
    public string ServiceNumber { get; set; } = string.Empty;

    [Required]
    public int UnitID { get; set; }

    [Required]
    public string Item { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending"; // Pending, Approved, Notapproved

    [ForeignKey("ServiceNumber")]
    public Soldier? Soldier { get; set; }

    [ForeignKey("UnitID")]
    public Unit? Unit { get; set; }
}