using Microsoft.AspNetCore.Authorization;

namespace DapperDemoApi.Services
{
    
    public class PermissionChecker : IAuthorizationHandler
    {
        private readonly IHttpContextAccessor _http;
        public PermissionChecker(IHttpContextAccessor http) => _http = http;

        public Task HandleAsync(AuthorizationHandlerContext context)
        {
            var permissions = _http.HttpContext?.User.FindFirst("permissions")?.Value;
            var list = permissions?.Split(',') ?? Array.Empty<string>();

            foreach (var req in context.Requirements.OfType<PermissionsRequirement>())
            {
                if (list.Contains(req.Permission))
                    context.Succeed(req);
            }

            return Task.CompletedTask;
        }
    }

    public class PermissionsRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionsRequirement(string permission) => Permission = permission;
    }

}
