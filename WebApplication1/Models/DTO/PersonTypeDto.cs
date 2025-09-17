using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class PersonTypeDto
    {
        [Key]
        public int Id { get; set; }
        public string Type { get; set; }
        public string? Description { get; set; }

    }
}
