using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class PersonSchoolDto
    {
        public int Id { get; set; }  
        public int SchoolId { get; set; }
        public int PersonId { get; set; }
        public bool IsActive { get; set; }

    }
}
