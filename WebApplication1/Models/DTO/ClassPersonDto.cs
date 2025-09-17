using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class ClassPersonDto
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public int ClassId { get; set; }
    }
}
