using ApiUserManagement.Handlers.Authorizers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace ApiUserManagement.Handlers;

public static class ArixAuthorizerHandler
{
    public static void ConfigureArixAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar un esquema de autenticación predeterminado
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = "BasicScheme";
            options.DefaultForbidScheme = "BasicScheme";
        }).AddScheme<AuthenticationSchemeOptions, ArixBasicAuthenticationHandler>("BasicScheme", options => { });

        // Registrar IHttpContextAccessor
        services.AddHttpContextAccessor();

        // Registrar el manejador personalizado
        services.AddSingleton<IAuthorizationHandler, ArixScopeRequirementHandler>();

        // Registrar una política genérica sin requisito específico        
        services.AddAuthorization(options =>
        {
            options.AddPolicy("ReadSetUser", policy => policy.Requirements.Add(new ArixScopeRequirement("set:usr/r")));
            options.AddPolicy("WriteSetUser", policy => policy.Requirements.Add(new ArixScopeRequirement("set:usr/w")));
            options.AddPolicy("UpdateSetUser", policy => policy.Requirements.Add(new ArixScopeRequirement("set:usr/u")));

            options.AddPolicy("ReadSetUserReq", policy => policy.Requirements.Add(new ArixScopeRequirement("set:usr:req/r")));
            options.AddPolicy("WriteSetUserReq", policy => policy.Requirements.Add(new ArixScopeRequirement("set:usr:req/w")));
            options.AddPolicy("UpdateSetUserReq", policy => policy.Requirements.Add(new ArixScopeRequirement("set:usr:req/u")));

            options.AddPolicy("ReadSetProf", policy => policy.Requirements.Add(new ArixScopeRequirement("set:prof/r")));
            options.AddPolicy("WriteSetProf", policy => policy.Requirements.Add(new ArixScopeRequirement("set:prof/w")));
            options.AddPolicy("UpdateSetProf", policy => policy.Requirements.Add(new ArixScopeRequirement("set:prof/u")));

            options.AddPolicy("ReadDashUser", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:usr/r")));

            options.AddPolicy("ReadDashSetUser", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:usr/r")));            
            options.AddPolicy("UpdateDashSetUser", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:usr/u")));

            options.AddPolicy("ReadDashSetProf", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:prof/r")));
            options.AddPolicy("UpdateDashSetProf", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:prof/u")));

            options.AddPolicy("ReadDashSetDash", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:dash/r")));
            options.AddPolicy("WriteDashSetDash", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:dash/w")));
            options.AddPolicy("UpdateDashSetDash", policy => policy.Requirements.Add(new ArixScopeRequirement("dash:set:dash/u")));
        });
    }
}