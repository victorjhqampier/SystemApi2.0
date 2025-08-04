using Amazon.CognitoIdentityProvider;
using Amazon.QuickSight;
using Amazon.QuickSight.Model;
using CognitoInfrastructure.Collections;
using CognitoInfrastructure.Commands;
using CognitoInfrastructure.Queries;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CognitoInfrastructure;

public static class CognitoSetting
{
    public static void AddInfrastructureAWSCognitoServices(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
    {    
        var cognitoOptions = new CognitoContext();
        var quicksightOptions = new QuickSightContext();

        if (isDevelopment)
        {
            configuration.GetSection("AWSCognito").Bind(cognitoOptions);
            configuration.GetSection("AWSQuickSight").Bind(quicksightOptions);
        }
        else
        {
            var environmentVariables = new Dictionary<string, string>
            {
                { nameof(cognitoOptions.UserPoolId), Environment.GetEnvironmentVariable("COGNITO_USER_POOL_ID") },
                { nameof(cognitoOptions.Region), Environment.GetEnvironmentVariable("COGNITO_REGION") },

                { nameof(quicksightOptions.AwsAccountId), Environment.GetEnvironmentVariable("QUICKSIGHT_ACCOUNT_ID") },
                { nameof(quicksightOptions.Region), Environment.GetEnvironmentVariable("QUICKSIGHT_REGION") },
                { nameof(quicksightOptions.AllowedDomain), Environment.GetEnvironmentVariable("QUICKSIGHT_ALLOWED_DOMAIN") }
            };

            var missingVariables = environmentVariables
                .Where(x => string.IsNullOrEmpty(x.Value))
                .Select(x => x.Key)
                .ToList();

            if (missingVariables.Any()) throw new InvalidOperationException("Variables no están definidas: " + string.Join(", ", missingVariables));            
                        
            cognitoOptions.UserPoolId = environmentVariables[nameof(cognitoOptions.UserPoolId)];
            cognitoOptions.Region = environmentVariables[nameof(cognitoOptions.Region)];

            quicksightOptions.AwsAccountId = environmentVariables[nameof(quicksightOptions.AwsAccountId)];
            quicksightOptions.Region = environmentVariables[nameof(quicksightOptions.Region)];
            quicksightOptions.AllowedDomain = environmentVariables[nameof(quicksightOptions.AllowedDomain)];
        }

        // Dependency injection
        services.AddAWSService<IAmazonCognitoIdentityProvider>();
        services.AddAWSService<IAmazonQuickSight>();
        services.Configure<CognitoContext>(options =>
        {
            options.UserPoolId = cognitoOptions.UserPoolId;
            options.Region = cognitoOptions.Region;
        });
        services.Configure<QuickSightContext>(options =>
        {
            options.AwsAccountId = quicksightOptions.AwsAccountId;
            options.Region = quicksightOptions.Region;
            options.AllowedDomain = quicksightOptions.AllowedDomain;
        });
        //services.AddScoped<IUserpoolCommandInfrastructure, UserpoolInfraCommand>();
        //services.AddScoped<IUserpoolQueryInfrastructure, UserpoolInfraQuery>();
        //services.AddScoped<IAwsDashboardQueryInfrastruture, QuicksightInfraQuery>();
    }
}