using Microsoft.AspNetCore.Authorization;

namespace ApiUserManagement.Handlers.Authorizers;

internal class ArixScopeRequirementHandler : AuthorizationHandler<ArixScopeRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ArixScopeRequirementHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ArixScopeRequirement requirement)
    {
        var headers = _httpContextAccessor.HttpContext.Request.Headers;

        if (headers.TryGetValue("axscope", out var axScopeHeader))
        {
            var scopes = axScopeHeader.ToString().Split(' ');

            if (scopes.Contains(requirement.RequiredScope))
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}