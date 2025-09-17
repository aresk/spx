using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class School
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)] 
        public string Name { get; set; }

        [StringLength(20)] 
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }

        [StringLength(100)] 
        public string Principal { get; set; }

        [StringLength(50)] 
        public string State { get; set; }

        [StringLength(30)]
        public string SchoolJoincode { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.UtcNow; // Default to current UTC time

        public DateTime LasteditDate { get; set; } = DateTime.UtcNow; // Default to current UTC time

        public int LasteditBy { get; set; }

        public short Status { get; set; }
    }
}
