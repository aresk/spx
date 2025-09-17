using Microsoft.AspNetCore.Authorization;
using SpreeXp.API.Business.Services;

namespace SpreeXp.API.Filters
{
    public class DynamicRoleHandler : AuthorizationHandler<DynamicRoleRequirement>
    {
        private readonly IRoleService _roleService;

        public DynamicRoleHandler(IRoleService roleService)
        {
            _roleService = roleService;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, DynamicRoleRequirement requirement)
        {
            var roles = _roleService.GetRoles();
            if (context.User.IsInRole(roles.FirstOrDefault()))
            {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }
    }

    public class DynamicRoleRequirement : IAuthorizationRequirement
    {
        public IEnumerable<string> RequiredRoles { get; }

        public DynamicRoleRequirement(IEnumerable<string> requiredRoles)
        {
            RequiredRoles = requiredRoles ?? throw new ArgumentNullException(nameof(requiredRoles));
        }
        public DynamicRoleRequirement()
        {
        }
        public bool IsUserInRequiredRoles(IEnumerable<string> userRoles)
        {
            return RequiredRoles.Any(userRoles.Contains);
        }
    }

}
