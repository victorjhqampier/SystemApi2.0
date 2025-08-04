using Microsoft.AspNetCore.Authorization;

namespace ApiUserManagement.Handlers.Authorizers;

internal class ArixScopeRequirement : IAuthorizationRequirement
{
    public string RequiredScope { get; }

    public ArixScopeRequirement(string requiredScope)
    {
        RequiredScope = requiredScope;
    }
}
