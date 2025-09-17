using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class CompanyDto
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string ABN { get; set; }
        public string Phone { get; set; }
    }
}
