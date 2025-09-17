using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class StudentUnit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Foreign Key Properties
        [Required]
        public int PersonId { get; set; }

        [Required]
        public int UnitId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(PersonId))]
        public virtual Person Person { get; set; }

        [ForeignKey(nameof(UnitId))]
        public virtual Unit Unit { get; set; }
    }
}
