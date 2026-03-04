using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sws.Models;

public class Soldier
{
    [Key]
    public string ServiceNumber { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    public string MiddleName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string Rank { get; set; } = string.Empty;

    [Required]
    public int UnitID { get; set; }

    public string Service { get; set; } = string.Empty; // e.g., Army, Navy, Air Force

    [Required]
    public UserRole Role { get; set; }

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [ForeignKey("UnitID")]
    public Unit? Unit { get; set; }
}