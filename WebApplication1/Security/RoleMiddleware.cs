namespace SpreeXp.API.Security
{
    // File: Middleware/RoleMiddleware.cs
    using Microsoft.AspNetCore.Http;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class RoleMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.User;
            var requiredRoles = new List<string> { "Admin", "User", "Manager" }; // Example roles

            if (user.Identity.IsAuthenticated && user.Claims.Any(c => c.Type == ClaimTypes.Role && requiredRoles.Contains(c.Value)))
            {
                // User is authorized
                await _next(context);
            }
            else
            {
                // User is not authorized
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            }
        }
    }

}
