using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoInfrastructure;
using Application.Usecases.LoggerCase;
using Application.Ports;
using Application.Usecases.ExampleCase;
using Domain.Containers;

/* ********************************************************************************************************          
# * Copyright © 2025 Arify Labs - All rights reserved.   
# * 
# * Info                  : System API Template.
# *
# * By                    : Victor Jhampier Caxi Maquera
# * Email/Mobile/Phone    : victorjhampier@gmail.com | 968991*14
# *
# * Creation date         : 03/08/2025
# * 
# * Docs for json Ignore
# * https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/ignore-properties
# **********************************************************************************************************/

namespace Application;

public static class ApplicationSetting
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        // Added Queue in Memory for Api Events
        services.AddSingleton<ApiEventContainer>(provider => new ApiEventContainer());

        //MongoDB Database
        services.AddInfrastructureLogServices(configuration, isDevelopment);
        //services.AddInfrastructureAWSCognitoServices(configuration, isDevelopment);
        //services.AddInfrastructureCoreServices(configuration, isDevelopment);

        //Dependency inyection        
        services.AddTransient<IErrorPort, EventUsecase>();
        services.AddTransient<IExamplePort, ExampleUsecase>();   
    }
}
