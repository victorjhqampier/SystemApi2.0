using Domain.Commons;
using Domain.Interfaces.Microservice;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoInfrastructure.Collections;
using MongoInfrastructure.Commands;
using MongoInfrastructure.Queries;
using System.Security.Cryptography.X509Certificates;

/********************************************************************************************************          
# * Copyright © 2025 Arify Labs - All rights reserved.   
# * 
# * Info                  : Template API System.
# *
# * By                    : Victor Jhampier Caxi Maquera
# * Email/Mobile/Phone    : victorjhampier@gmail.com | 968991*14
# *
# * Creation date         : 03/08/2024
# * 
# **********************************************************************************************************/

namespace MongoInfrastructure;

public static class MongoSetting
{
    public static void AddInfrastructureLogServices(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {
        // Add Conection to MongoDB
        services.Configure<MongodbContext>(
            isDevelopment ? ConnectionCommon.CreateMongoConnection(configuration.GetSection("MongoStoreDatabase")) :
            ConnectionCommon.CreateMongoConnection(configuration.GetSection("MongoStoreDatabase"), Environment.GetEnvironmentVariable("MONGO_DB_SERVER"), Environment.GetEnvironmentVariable("MONGO_DB_NAME"), Environment.GetEnvironmentVariable("MONGO_DB_USER"), Environment.GetEnvironmentVariable("MONGO_DB_PASSWD"))
        );

        if (!isDevelopment) // If use .pem
        {
            X509Store localTrustStore = new X509Store(StoreName.Root);
            X509Certificate2Collection certificateCollection = new X509Certificate2Collection();
            certificateCollection.Import("/etc/ssl/certs/global-bundle.pem");
            try
            {
                localTrustStore.Open(OpenFlags.ReadWrite);
                localTrustStore.AddRange(certificateCollection);
            }
            catch (Exception ex)
            {
                Console.WriteLine("AWS Root certificate import failed: " + ex.Message);
            }
            finally
            {
                localTrustStore.Close();
            }
        }

        // Add Dependency Injection
        services.AddScoped<IMicroserviceConfigQuery, ConfigQueryInfrastructure>();
        services.AddScoped<IMicroserviceTrackingCommand, TrackingCommandInfrastructure>();
    }
}
