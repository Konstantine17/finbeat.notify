using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using OneOf;

namespace FinBeat.Notify.Presentation.Api.Utilities;

[ExcludeFromCodeCoverage, GenerateOneOf]
public partial class ClientIdOrProblem : OneOfBase<Guid, ValidationProblem>;

public static class ClaimsPrincipalExtensions
{
    /*public static bool TryGetClientId(this ClaimsPrincipal user, out ClientIdOrProblem clientIdOrProblem)
    {
        var clientIdString = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(clientIdString) || !Guid.TryParse(clientIdString, out var clientId))
        {
            clientIdOrProblem = TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                { ClaimTypes.NameIdentifier, ["Client ID is required."] },
            });
            
            return false;
        }
        
        clientIdOrProblem = clientId;
        Activity.Current?.SetTag("user", clientId);
        
        return true;
    }
    
    public static Guid? FindClientId(this ClaimsPrincipal user)
    {
        var clientIdString = user.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrWhiteSpace(clientIdString) || !Guid.TryParse(clientIdString, out var clientId))
            return null;

        return clientId;
    }
    
    public static string? FindClientIdString(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier);
    }*/
}
