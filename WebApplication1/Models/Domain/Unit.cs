using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class Unit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)] // Adjust based on expected length
        public string Name { get; set; }

        [StringLength(100)] // Adjust based on expected length
        public string Title { get; set; }

        [StringLength(1000)] // Adjust based on expected length
        public string Description { get; set; }

        [Required]
        public short Status { get; set; } // can be used to set the template

        public bool isActive { get; set; } 


        // Foreign Key Property
        public int? BattlePassId { get; set; }

        // Navigation Property
        [ForeignKey(nameof(BattlePassId))]
        public virtual ICollection<UnitTask> UnitTasks { get; set; }

    }
}
