using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpreeXp.API.Models.Domain
{
    public class Person
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Person Id")]
        public int Id { get; set; }

        public string Firstname { get; set; }

        public string Lastname { get; set; }

        public string Username { get; set; }

        public string? PasswordHash { get; set; }

        public string Password { get; set; }


        public string Email { get; set; }

        public string? Occupation { get; set; }

        public string? Title { get; set; }

        public string? Address { get; set; }

        public string? Country { get; set; }


        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true; // Default value

        [Required]
        public int PersonTypeId { get; set; }

        [ForeignKey(nameof(PersonTypeId))]
        public virtual PersonType PersonType { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; private set; } = DateTime.UtcNow;


        // Computed Fullname
        [NotMapped]  // Marked as not mapped to database
        public string FullName
        {
            get
            {
                // Return a concatenated Fullname, with proper handling for null values
                return string.Join(" ", Firstname, Lastname).Trim();
            }
        }

    }
}
