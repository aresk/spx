using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class PersonWithSchoolDto
    {
        public PersonDto Person { get; set; }
        public int? SchoolId { get; set; }  // Optional, in case you don't always want to link to a school

    }
}
