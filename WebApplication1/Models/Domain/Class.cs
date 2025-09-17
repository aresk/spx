

using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class Class
    {
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    public short Year { get; set; } 

    [StringLength(150)] 
    public string Title { get; set; } 

    [StringLength(500)]
    public string Description { get; set; } 

    [Required]
    public DateTime CreateDate { get; set; } 

    [Required]
    public short Status { get; set; } 

    //[Required]
    public int CreatedBy { get; set; }

    [StringLength(20)] 
    public string JoinCode { get; set; }
    }
}
