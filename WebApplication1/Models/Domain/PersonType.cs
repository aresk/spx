
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpreeXp.API.Models.Domain
{
    public class PersonType
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)] // Adjust length based on the expected type size
        public string Type { get; set; }

        [StringLength(200)] // Adjust length based on the expected description size
        public string? Description { get; set; }

    }
}
