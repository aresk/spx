

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class ClassUnit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UnitId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [ForeignKey(nameof(UnitId))]
        public virtual Unit Unit { get; set; }

        [ForeignKey(nameof(ClassId))]
        public virtual Class Class { get; set; }
    }
}
