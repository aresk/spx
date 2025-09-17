using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Detail { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

        public short XpSizeId { get; set; }
        public TaskType TaskType { get; set; } = TaskType.Simple;

        public short Order { get; set; }

        //this is not a DB field but when API is called with this
        //we will populate the unit taks table with those ID pair
        public int? LinkToUnitId { get; set; } = null;

        public DateOnly ? DueDate { get; set; }
        public DateTime CreatedDate { get; set; }//this is for DB purpose
        public DateOnly ? StartDate { get; set; }

        public short WeekOrder { get; set; }

        public string WeekLabel { get; set; }

    }
    public enum TaskType
    {
        Simple = 0,
        Sticker = 1
    }
}
