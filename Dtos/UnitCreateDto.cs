using System.ComponentModel.DataAnnotations;

namespace sws.Dtos
{
    public class UnitCreateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string UnitName { get; set; } = string.Empty;
    }
}
