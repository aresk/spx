namespace SpreeXp.API.Filters
{
    // File: Attributes/CustomAuthorizeAttribute.cs
    using Microsoft.AspNetCore.Authorization;

    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        public CustomAuthorizeAttribute(params string[] roles)
        {
            Roles = string.Join(",", roles);
        }
    }

}
