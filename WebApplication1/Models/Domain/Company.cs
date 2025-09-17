using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class Company
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [StringLength(100)] 
        public string Name { get; set; }

        [StringLength(255)] 
        public string Address { get; set; }

        [StringLength(20)]
        public string ABN { get; set; }

        [Phone] 
        [StringLength(15)] 
        public string Phone { get; set; }
    }
}
