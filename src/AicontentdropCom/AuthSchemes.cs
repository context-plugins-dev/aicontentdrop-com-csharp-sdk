using AicontentdropCom.Core;
using AicontentdropCom.Core.Authentication;
using AicontentdropCom.Core.Authentication.Bearer;

namespace AicontentdropCom;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyAuth { get; }

    public AuthSchemes(AicontentdropComClientOptions options)
    {
        ApiKeyAuth =
            BearerAuthScheme.Create(
                "ApiKeyAuth",
                options.ApiKeyAuthProvider,
                options.ApiKeyAuth ?? EnvironmentVariables.Get("AICONTENTDROP_COM_API_KEY_AUTH"));
    }
}
