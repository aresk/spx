using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class XpSizeDescription
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Range(0, short.MaxValue, ErrorMessage = "XpSize must be a positive value.")]
        public short XpSize { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Description length can't be more than 500 characters.")]
        public string Description { get; set; }
    }
}
