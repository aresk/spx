using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class PersonSchool
    {
        [Key]
        public int Id { get; set; }
        //public School School { get; set; }
        //public Person Person { get; set; }

        public int PersonId { get; set; } // Foreign key property
        public int SchoolId { get; set; } // Foreign key property

        // Navigation properties
        public virtual Person Person { get; set; }
        public virtual School School { get; set; }

        public bool IsActive { get; set; }


    }
}
