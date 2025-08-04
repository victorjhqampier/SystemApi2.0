using Amazon.QuickSight;
using Amazon.QuickSight.Model;
using CognitoInfrastructure.Collections;
using Microsoft.Extensions.Options;

namespace CognitoInfrastructure.Queries;

public class QuicksightInfraQuery //: IAwsDashboardQueryInfrastruture
{
    private readonly IAmazonQuickSight _quickSightClient;
    private readonly QuickSightContext _quickSightContext;

    public QuicksightInfraQuery(IAmazonQuickSight quickSightClient, IOptions<QuickSightContext> quickSightOptions)
    {
        _quickSightClient = quickSightClient;
        _quickSightContext = quickSightOptions.Value;
    }

    public async Task<string> GenerateEmbedUrlAsync(string idDashQuicksight, List<KeyValuePair<string, string>> sessionTags, int sessionTime)
    { 
        var request = new GenerateEmbedUrlForAnonymousUserRequest
        {
            AwsAccountId = _quickSightContext.AwsAccountId,
            Namespace = "default",
            AuthorizedResourceArns = new List<string> { $"arn:aws:quicksight:{_quickSightContext.Region}:{_quickSightContext.AwsAccountId}:dashboard/{idDashQuicksight}" },
            ExperienceConfiguration = new AnonymousUserEmbeddingExperienceConfiguration
            {
                Dashboard = new AnonymousUserDashboardEmbeddingConfiguration
                {
                    InitialDashboardId = idDashQuicksight
                }
            },
            SessionLifetimeInMinutes = sessionTime,
            SessionTags = sessionTags.Select(tag => new SessionTag
            {
                Key = tag.Key,
                Value = tag.Value
            }).ToList(),
            AllowedDomains = new List<string> { _quickSightContext.AllowedDomain }
        };

        var response = await _quickSightClient.GenerateEmbedUrlForAnonymousUserAsync(request);

        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            return response.EmbedUrl;
        }

        throw new Exception($"Error al generar URL embebida: {response.HttpStatusCode}");
    }
}
