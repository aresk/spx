using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    //Extends default DTO by ignoring
    public class CreatePersonDto : PersonDto
    {
        public new int Id { get; set; } = default;
        public new string? PasswordHash { get; set; } = default;
        public new string? Password { get; set; } = default;
        public new int isActive { get; set; } = default;
        public new int CreatedBy { get; set; } = default;
    }
}
