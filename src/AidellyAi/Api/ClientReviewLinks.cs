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
using AidellyAi.Requests.ClientReviewLinks;

namespace AidellyAi.Api;

/// <summary>
/// Client review portal links (#1347). Allow clients to review and provide feedback
/// on posts before publication, without requiring an Aidelly account.
/// </summary>
public sealed class ClientReviewLinks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ClientReviewLinks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a client review link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientReviewLinksResponseCreateClientReviewLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateClientReviewLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new client review link for the workspace. The raw portal token
    /// is returned exactly once in the response; it is never stored or listed again.
    /// Only the SHA-256 hash persists server-side.
    /// </remarks>
    public Task<ClientReviewLinksResponseCreateClientReviewLink> CreateClientReviewLink(CreateClientReviewLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/client-review-links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientReviewLinksResponseCreateClientReviewLink>(),
            CreateClientReviewLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a client review link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientReviewLinksResponseCreateClientReviewLink"/> of <see cref="CreateClientReviewLinkError"/> instance.</returns>
    /// <remarks>
    /// Creates a new client review link for the workspace. The raw portal token
    /// is returned exactly once in the response; it is never stored or listed again.
    /// Only the SHA-256 hash persists server-side.
    /// </remarks>
    public Task<ApiResult<ClientReviewLinksResponseCreateClientReviewLink, CreateClientReviewLinkError>> CreateClientReviewLinkAsResult(CreateClientReviewLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/client-review-links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ClientReviewLinksResponseCreateClientReviewLink>(),
            CreateClientReviewLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List client review links for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientReviewLinksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListClientReviewLinksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all client review links in the workspace. The portal token
    /// hash is never returned; it is only provided once at creation.
    /// </remarks>
    public Task<ClientReviewLinksResponse> ListClientReviewLinks(ListClientReviewLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/client-review-links"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClientReviewLinksResponse>(),
            ListClientReviewLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List client review links for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientReviewLinksResponse"/> of <see cref="ListClientReviewLinksError"/> instance.</returns>
    /// <remarks>
    /// Returns all client review links in the workspace. The portal token
    /// hash is never returned; it is only provided once at creation.
    /// </remarks>
    public Task<ApiResult<ClientReviewLinksResponse, ListClientReviewLinksError>> ListClientReviewLinksAsResult(ListClientReviewLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/client-review-links"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClientReviewLinksResponse>(),
            ListClientReviewLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a client review link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClientReviewLinksResponseRevokeClientReviewLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeClientReviewLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes a client review link by setting its revoked_at timestamp and
    /// disabling it. Existing portal access is immediately blocked.
    /// </remarks>
    public Task<ClientReviewLinksResponseRevokeClientReviewLink> RevokeClientReviewLink(RevokeClientReviewLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/client-review-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ClientReviewLinksResponseRevokeClientReviewLink>(),
            RevokeClientReviewLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a client review link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClientReviewLinksResponseRevokeClientReviewLink"/> of <see cref="RevokeClientReviewLinkError"/> instance.</returns>
    /// <remarks>
    /// Revokes a client review link by setting its revoked_at timestamp and
    /// disabling it. Existing portal access is immediately blocked.
    /// </remarks>
    public Task<ApiResult<ClientReviewLinksResponseRevokeClientReviewLink, RevokeClientReviewLinkError>> RevokeClientReviewLinkAsResult(RevokeClientReviewLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/client-review-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ClientReviewLinksResponseRevokeClientReviewLink>(),
            RevokeClientReviewLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
