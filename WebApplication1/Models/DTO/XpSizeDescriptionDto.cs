using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class XpSizeDescriptionDto
    {
        public int Id { get; set; }
        public short XpSize { get; set; }
        public string Description { get; set; }
    }
}
