using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class ClassDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [DefaultValue("2024")]
        [Range(1900, 2100, ErrorMessage = "Year must be between 1900 and 2100.")]
        public short Year { get; set; } = (short)DateTime.Now.Year;


        [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
        public string Title { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.Now;

        [DefaultValue("1")]
        [Range(1, 2, ErrorMessage = "Status must be either 1 or 2.")]
        public short Status { get; set; } = 1;

        public int CreatedBy { get; set; } = 1;//Admin

        [DefaultValue("JOIN123")]

        [StringLength(10, ErrorMessage = "JoinCode cannot exceed 10 characters.")]
        public string JoinCode { get; set; }
    }
}
