using System.ComponentModel.DataAnnotations;

namespace sws.Dtos
{
    public class UnitUpdateDto
    {
        public int UnitID { get; set; }  // required for update

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string UnitName { get; set; } = string.Empty;
    }
}
