using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class PersonDto
    {
        // Id should not be included in create DTOs to avoid manual assignment
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string Firstname { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string Lastname { get; set; }

        public string ? Fullname { get; set; }


        [Required]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; }

        // PasswordHash is typically used internally and not exposed in DTOs
        public string? PasswordHash { get; set; }

        // Password is generally not included in DTOs for security reasons
        [Required]
        public string Password { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
        public string Email { get; set; }

        [StringLength(100, ErrorMessage = "Occupation cannot exceed 100 characters.")]
        public string? Occupation { get; set; }

        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string? Title { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string? Address { get; set; }

        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        public string? Country { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true; // Default value

        [Required]
        public int PersonTypeId { get; set; } = 1;

        [Required]
        public int CreatedBy { get; set; } = 1;

        // CreatedDate is usually not included in DTOs, it's managed by the system
        //public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
