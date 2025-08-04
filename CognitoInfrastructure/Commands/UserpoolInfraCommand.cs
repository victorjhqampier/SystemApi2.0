using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using CognitoInfrastructure.Collections;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CognitoInfrastructure.Commands;

public class UserpoolInfraCommand //: IUserpoolCommandInfrastructure
{
    private readonly IAmazonCognitoIdentityProvider _cognitoProvider;
    private readonly CognitoContext _cognitoSettings;
    private readonly ILogger<UserpoolInfraCommand> _logger;

    public UserpoolInfraCommand(IAmazonCognitoIdentityProvider cognitoProvider, IOptions<CognitoContext> cognitoSettings, ILogger<UserpoolInfraCommand> logger)
    {
        _cognitoProvider = cognitoProvider;
        _cognitoSettings = cognitoSettings.Value;
        _logger = logger;
    }

    public async Task<bool> UpdateUserDataAsync(string adUser, string idAccount, string axscope)
    {
        try
        {
            await _cognitoProvider.AdminUpdateUserAttributesAsync(new AdminUpdateUserAttributesRequest
            {
                UserPoolId = _cognitoSettings.UserPoolId,
                Username = adUser,
                UserAttributes = new List<AttributeType>
                {
                    new AttributeType { Name = "custom:account", Value = idAccount },
                    new AttributeType { Name = "custom:aduser", Value = adUser },
                    new AttributeType { Name = "custom:axscope", Value = axscope }
                }
            });
            return true;
        }
        catch (UserNotFoundException ex)
        {
            _logger.LogWarning($"User not found: {ex.Message}");
            return false;
        }
        catch (NotAuthorizedException ex)
        {
            _logger.LogWarning($"Not authorized: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
    }

    public async Task<bool> UpdateUserScopeAsync(string adUser, string axscope)
    {
        try
        {
            await _cognitoProvider.AdminUpdateUserAttributesAsync(new AdminUpdateUserAttributesRequest
            {
                UserPoolId = _cognitoSettings.UserPoolId,
                Username = adUser,
                UserAttributes = new List<AttributeType>
                {
                    new AttributeType { Name = "custom:axscope", Value = axscope }
                }
            });
            return true;
        }
        catch (UserNotFoundException ex)
        {
            _logger.LogError($"User not found: {ex.Message}");
            return false;
        }
        catch (NotAuthorizedException ex)
        {
            _logger.LogError($"Not authorized: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
    }
}
