using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class AddPersonListToClassDto
    {
        public int ClassId { get; set; }
        public List<int> PersonIds { get; set; }

    }
}
