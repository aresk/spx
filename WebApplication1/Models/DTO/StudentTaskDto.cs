using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class StudentTaskDto
    {

        //Todo: check this
        public int Id { get; set; }
        public int PersonId { get; set; }
        public PersonDto Person { get; set; }
        public int TaskId { get; set; }
        public TaskDto Task { get; set; }
        public short Grade { get; set; }
        public TaskStatus Status { get; set; }

        /*   public int Id { get; set; }

           public int PersonId { get; set; }
           public short Grade { get; set; }
           public short Status { get; set; }
           public int UnitId { get; set; }
           public int TaskId { get; set; }*/


    }
}
