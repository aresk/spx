using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class UnitTaskDto
    {
        public int Id { get; set; }
        public int UnitId { get; set; }  
        public int TaskId { get; set; }  

    }
}
