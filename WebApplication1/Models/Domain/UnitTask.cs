
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpreeXp.API.Models.Domain
{
    public class UnitTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int UnitId { get; set; }

        [Required]
        [ForeignKey(nameof(UnitId))]
        public virtual Unit Unit { get; set; }

        [Required]
        public int TaskId { get; set; }

        [Required]
        [ForeignKey(nameof(TaskId))]
        public virtual Task Task { get; set; }

    }
}
