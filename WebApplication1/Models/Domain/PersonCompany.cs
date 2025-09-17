namespace SpreeXp.API.Models.Domain
{
    //ToDo: validate this file
    public class PersonCompany
    {
        public int Id { get; set; }
   
        public Person Person { get; set; }
        public Company Company { get; set; }  
    }
}
