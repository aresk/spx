using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class SchoolDto
    {
        public int Id { get; set; }
	    public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Principal { get; set; }
        public string State { get; set; }
        public string SchoolJoincode { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime  LasteditDate { get; set; }
        public int LasteditBy { get; set; }
        public short Status { get; set; }
    }
}
