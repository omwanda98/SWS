using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sws.Models;

public class Leave
{
    [Key]
    public int LID { get; set; }

    [Required]
    public string Reason { get; set; } = string.Empty;

    [Required]
    public int Duration { get; set; } // in days

    [Required]
    public string Destination { get; set; } = string.Empty;

    [Required]
    public string ServiceNumber { get; set; } = string.Empty;

    public bool HODapproved { get; set; } = false;
    public bool Adjutantapproved { get; set; } = false;
    public bool CommandingOfficerApproved { get; set; } = false;

    [ForeignKey("ServiceNumber")]
    public Soldier? Soldier { get; set; }
}