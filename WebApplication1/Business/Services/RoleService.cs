namespace SpreeXp.API.Business.Services
{
    public interface IRoleService
    {
        IEnumerable<string> GetRoles();
    }

    public class RoleService : IRoleService
    {
        public IEnumerable<string> GetRoles()
        {
            // Fetch roles from a database or other dynamic source
            return new List<string> { "Admin", "User", "Manager" }; // Example roles
        }
    }


}
