using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class StudentUnitDto
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public int UnitId { get; set; }  
    }
}
