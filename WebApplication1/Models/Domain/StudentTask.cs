using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class StudentTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Foreign Key Properties
        [Required]
        public int PersonId { get; set; }

        [Required]
        public int UnitId { get; set; }

        [Required]
        public int TaskId { get; set; }

        public int? CompletedByHeroId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(PersonId))]
        public virtual Person Person { get; set; }

        [ForeignKey(nameof(UnitId))]
        public virtual Unit Unit { get; set; } //THIS MAY NOT BE REQUIRED

        [ForeignKey(nameof(TaskId))]
        public virtual Task Task { get; set; }

        // Other Properties
        [Range(0, 100)] // Assuming Grade is between 0 and 100
        public short Grade { get; set; }

        [Required]
        public TaskStatus Status { get; set; } // Use an enum for Status

        [ForeignKey(nameof(CompletedByHeroId))]

        public bool isClaimed { get; set; } = true;//once completed the student can claim the xp
    }

    // Enum for Task Status
    public enum TaskStatus
    {
        NotStarted,    // 0
        InProgress,    // 1
        Completed,     // 2
        Submitted,     // 3
        Graded         // 4
    }
}
