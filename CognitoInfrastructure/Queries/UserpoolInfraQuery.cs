
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using CognitoInfrastructure.Collections;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CognitoInfrastructure.Queries;

public class UserpoolInfraQuery //: IUserpoolQueryInfrastructure
{
    private readonly IAmazonCognitoIdentityProvider _cognitoProvider;
    private readonly CognitoContext _cognitoSettings;
    private readonly ILogger<UserpoolInfraQuery> _logger;

    public UserpoolInfraQuery(IAmazonCognitoIdentityProvider cognitoProvider, IOptions<CognitoContext> cognitoSettings, ILogger<UserpoolInfraQuery> logger)
    {
        _cognitoProvider = cognitoProvider;
        _cognitoSettings = cognitoSettings.Value;
        _logger = logger;
    }
    //public async Task<UserEntity?> GetUserDetailAsync(string adUser)
    //{
    //    try
    //    {
    //        var response = await _cognitoProvider.AdminGetUserAsync(new AdminGetUserRequest
    //        {
    //            UserPoolId = _cognitoSettings.UserPoolId,
    //            Username = adUser
    //        });

    //        var userEntity = new UserEntity
    //        {
    //            IdUser = response.Username,
    //            User = GetAttributeValue(response, "custom:aduser"),
    //            Email = GetAttributeValue(response, "email"),
    //            FirstName = GetAttributeValue(response, "given_name"),
    //            LastName = GetAttributeValue(response, "custom:surname"),
    //            Description = GetAttributeValue(response, "custom:user"),
    //            Profiles = 0,
    //            Status = response.Enabled,
    //            createdAt = response.UserCreateDate,
    //            updatedAt = response.UserLastModifiedDate
    //        };

    //        return userEntity;
    //    }
    //    catch (UserNotFoundException ex)
    //    {
    //        _logger.LogWarning($"User not found: {ex.Message}");
    //        return null;
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex.Message);
    //        return null;
    //    }
    //}

    private string? GetAttributeValue(AdminGetUserResponse response, string attributeName)
    {
        return response.UserAttributes.Find(attr => attr.Name == attributeName)?.Value;
    }
}
