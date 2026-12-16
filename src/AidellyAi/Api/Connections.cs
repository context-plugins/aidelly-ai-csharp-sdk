using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Errors;
using AidellyAi.Models;
using AidellyAi.Requests.Connections;

namespace AidellyAi.Api;

public sealed class Connections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Connections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List social connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SocialConnectionsEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSocialConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List available social connections for publishing.
    /// </remarks>
    public Task<SocialConnectionsEnvelope> ListSocialConnections(ListSocialConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/social-connections"),
            [],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SocialConnectionsEnvelope>(),
            ListSocialConnectionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List social connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SocialConnectionsEnvelope"/> of <see cref="ListSocialConnectionsError"/> instance.</returns>
    /// <remarks>
    /// List available social connections for publishing.
    /// </remarks>
    public Task<ApiResult<SocialConnectionsEnvelope, ListSocialConnectionsError>> ListSocialConnectionsAsResult(ListSocialConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/social-connections"),
            [],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SocialConnectionsEnvelope>(),
            ListSocialConnectionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
