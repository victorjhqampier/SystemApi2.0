using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ApiUserManagement.Handlers.Authorizers;

internal class ArixAuthorizeAttribute : TypeFilterAttribute
{
    public ArixAuthorizeAttribute(string policy) : base(typeof(ArixAuthorizeFilter))
    {
        Arguments = new object[] { policy };
    }

    private class ArixAuthorizeFilter : IAuthorizationFilter
    {
        private readonly string _policy;

        public ArixAuthorizeFilter(string policy)
        {
            _policy = policy;
        }

        public async void OnAuthorization(AuthorizationFilterContext context)
        {
            var authorizationService = context.HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();

            var result = await authorizationService.AuthorizeAsync(context.HttpContext.User, _policy);

            if (!result.Succeeded)
            {
                context.Result = new ForbidResult(); // Devuelve 403 Forbidden si no se autoriza
            }
        }
    }
}