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
using AidellyAi.Requests.Links;

namespace AidellyAi.Api;

public sealed class Links
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Links(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a short link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateShortLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a manual short link on the workspace. The same target URL with
    /// kind=manual will produce a new link each call; for posts and bio links,
    /// the publish path dedupes automatically.
    /// </remarks>
    public Task<GenericResponse> CreateShortLink(CreateShortLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenericResponse>(),
            CreateShortLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a short link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericResponse"/> of <see cref="CreateShortLinkError"/> instance.</returns>
    /// <remarks>
    /// Creates a manual short link on the workspace. The same target URL with
    /// kind=manual will produce a new link each call; for posts and bio links,
    /// the publish path dedupes automatically.
    /// </remarks>
    public Task<ApiResult<GenericResponse, CreateShortLinkError>> CreateShortLinkAsResult(CreateShortLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenericResponse>(),
            CreateShortLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a short link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LinksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteShortLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently deletes a short link. The <c>/l/</c> redirector stops
    /// resolving and the link's click log is removed with it
    /// (<c>short_link_clicks</c> cascades).
    /// <para>
    /// Unknown ids and ids belonging to another workspace both return 404 —
    /// there is no distinct code for "exists but not yours".
    /// </para>
    /// </remarks>
    public Task<LinksResponse> DeleteShortLink(DeleteShortLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<LinksResponse>(),
            DeleteShortLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a short link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LinksResponse"/> of <see cref="DeleteShortLinkError"/> instance.</returns>
    /// <remarks>
    /// Permanently deletes a short link. The <c>/l/</c> redirector stops
    /// resolving and the link's click log is removed with it
    /// (<c>short_link_clicks</c> cascades).
    /// <para>
    /// Unknown ids and ids belonging to another workspace both return 404 —
    /// there is no distinct code for "exists but not yours".
    /// </para>
    /// </remarks>
    public Task<ApiResult<LinksResponse, DeleteShortLinkError>> DeleteShortLinkAsResult(DeleteShortLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<LinksResponse>(),
            DeleteShortLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List short links for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListShortLinksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the workspace's first-party short links (<c>/l/</c> URLs).
    /// Active links only by default.
    /// </remarks>
    public Task<GenericListResponse> ListShortLinks(ListShortLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/links"),
            [],
            [
                new Param("active_only", request.ActiveOnly),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListShortLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List short links for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericListResponse"/> of <see cref="ListShortLinksError"/> instance.</returns>
    /// <remarks>
    /// Returns the workspace's first-party short links (<c>/l/</c> URLs).
    /// Active links only by default.
    /// </remarks>
    public Task<ApiResult<GenericListResponse, ListShortLinksError>> ListShortLinksAsResult(ListShortLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/links"),
            [],
            [
                new Param("active_only", request.ActiveOnly),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListShortLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
