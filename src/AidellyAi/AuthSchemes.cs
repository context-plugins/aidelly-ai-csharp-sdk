using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.Authentication.Bearer;
using AidellyAi.Core.Authentication.OAuth2;
using AidellyAi.Core.Authentication.OAuth2.AuthorizationCode;

namespace AidellyAi;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme Oauth2 { get; }

    public AuthSchemes(AidellyAiClientOptions options, Server server, RawClient rawClient, UriFactory urlFactory)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("AIDELLY_AI_BEARER_AUTH"));
        Oauth2 =
            OAuth2RefreshableScheme<OAuth2AuthorizationCodeCredentials>.Create(
                "Oauth2",
                options.Oauth2,
                OAuth2AuthorizationCodeStrategy.ForBasicAuthRequest(
                    server.AuthServer("/authorize"),
                    server.AuthServer("/token"),
                    rawClient,
                    urlFactory),
                options.TimeProvider,
                scope: "posts:write posts:read photos:write media:write connections:read webhooks:manage approvals:read approvals:write inbox:read inbox:write automations:read automations:write queues:read queues:write destination-presets:read destination-presets:write calendar:read calendar:write analytics:read analytics:write brand:read brand:write workspaces:read workspaces:write team:read team:write repurpose:read repurpose:write ideas:read ideas:write links:read links:write connect_links:read connect_links:write bio:read bio:write image_editor:read image_editor:write viral_trends:read creators:read creators:write competitors:read competitors:write reports:read reports:write tasks:read tasks:write white-label:read white-label:write drafts:read drafts:write activity:read credits:read comments:read comments:write prompts:read prompts:write");
    }
}
