using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class LoginRequestDto
    {

        int userId;

        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
