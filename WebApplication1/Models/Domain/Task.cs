
using SpreeXp.API.Models.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpreeXp.API.Models.Domain
{
    public class Task
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)] // Adjust based on expected length
        public string Name { get; set; }

        [StringLength(500)] // Adjust based on expected length
        public string Detail { get; set; }

        [StringLength(1000)] // Adjust based on expected length
        public string Description { get; set; }

        [StringLength(200)] // Adjust based on expected length
        public string ImageUrl { get; set; }

        public DateOnly? DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateOnly? StartDate { get; set; }

        [Required]
        public short XpSizeId { get; set; }

        [Required]
        public short Order { get; set; }//Can be used for week?

        public short WeekOrder { get; set; }

        public string WeekLabel { get; set; }

        [Required]
        public int TaskTypeId { get; set; }

        public virtual ICollection<UnitTask> UnitTasks { get; set; }

        [NotMapped]
        public TaskType TaskType
        {
            get => (TaskType)TaskTypeId;
            set => TaskTypeId = (int)value;
        }

    }
    //this is repeated both in dto and class make it unique
    public enum TaskType
    {
        Simple = 0,
        Sticker = 1
    }

}
