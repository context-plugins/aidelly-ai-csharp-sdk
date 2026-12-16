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
using AidellyAi.Requests.ConnectLinks;

namespace AidellyAi.Api;

public sealed class ConnectLinks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConnectLinks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConnectLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an OAuth connect link for the workspace. The raw URL is
    /// returned once; clients must store it. Only the hash is stored server-side.
    /// </remarks>
    public Task<GenericResponse> CreateConnectLink(CreateConnectLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenericResponse>(),
            CreateConnectLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericResponse"/> of <see cref="CreateConnectLinkError"/> instance.</returns>
    /// <remarks>
    /// Creates an OAuth connect link for the workspace. The raw URL is
    /// returned once; clients must store it. Only the hash is stored server-side.
    /// </remarks>
    public Task<ApiResult<GenericResponse, CreateConnectLinkError>> CreateConnectLinkAsResult(CreateConnectLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenericResponse>(),
            CreateConnectLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List social connections made through an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectLinkConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the social connections created through this OAuth connect link,
    /// including platform, username, and connection timestamp.
    /// </remarks>
    public Task<GenericListResponse> ListConnectLinkConnections(ListConnectLinkConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-links/{id}/connections"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListConnectLinkConnectionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List social connections made through an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericListResponse"/> of <see cref="ListConnectLinkConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Returns the social connections created through this OAuth connect link,
    /// including platform, username, and connection timestamp.
    /// </remarks>
    public Task<ApiResult<GenericListResponse, ListConnectLinkConnectionsError>> ListConnectLinkConnectionsAsResult(ListConnectLinkConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-links/{id}/connections"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListConnectLinkConnectionsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List OAuth connect links for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectLinksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the workspace's OAuth connect links, used to allow clients
    /// to connect social accounts without an Aidelly account.
    /// </remarks>
    public Task<GenericListResponse> ListConnectLinks(ListConnectLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-links"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListConnectLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List OAuth connect links for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericListResponse"/> of <see cref="ListConnectLinksError"/> instance.</returns>
    /// <remarks>
    /// Returns the workspace's OAuth connect links, used to allow clients
    /// to connect social accounts without an Aidelly account.
    /// </remarks>
    public Task<ApiResult<GenericListResponse, ListConnectLinksError>> ListConnectLinksAsResult(ListConnectLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-links"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListConnectLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeConnectLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes an OAuth connect link, preventing further use. Existing
    /// connections remain in the audit log.
    /// </remarks>
    public Task<GenericResponse> RevokeConnectLink(RevokeConnectLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<GenericResponse>(),
            RevokeConnectLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericResponse"/> of <see cref="RevokeConnectLinkError"/> instance.</returns>
    /// <remarks>
    /// Revokes an OAuth connect link, preventing further use. Existing
    /// connections remain in the audit log.
    /// </remarks>
    public Task<ApiResult<GenericResponse, RevokeConnectLinkError>> RevokeConnectLinkAsResult(RevokeConnectLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<GenericResponse>(),
            RevokeConnectLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConnectLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the title or enabled status of an OAuth connect link.
    /// </remarks>
    public Task<GenericResponse> UpdateConnectLink(UpdateConnectLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connect-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenericResponse>(),
            UpdateConnectLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an OAuth connect link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericResponse"/> of <see cref="UpdateConnectLinkError"/> instance.</returns>
    /// <remarks>
    /// Updates the title or enabled status of an OAuth connect link.
    /// </remarks>
    public Task<ApiResult<GenericResponse, UpdateConnectLinkError>> UpdateConnectLinkAsResult(UpdateConnectLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connect-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenericResponse>(),
            UpdateConnectLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
