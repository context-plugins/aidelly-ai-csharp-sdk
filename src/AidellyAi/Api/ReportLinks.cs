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
using AidellyAi.Requests.ReportLinks;

namespace AidellyAi.Api;

public sealed class ReportLinks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ReportLinks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a report share link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportLinksResponseCreateReportLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReportLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a shareable link to a report. Live mode allows automatic
    /// updates and requires a cadence (weekly or monthly). Snapshot mode
    /// is a static point-in-time link.
    /// </remarks>
    public Task<ReportLinksResponseCreateReportLink> CreateReportLink(CreateReportLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/report-links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportLinksResponseCreateReportLink>(),
            CreateReportLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a report share link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportLinksResponseCreateReportLink"/> of <see cref="CreateReportLinkError"/> instance.</returns>
    /// <remarks>
    /// Creates a shareable link to a report. Live mode allows automatic
    /// updates and requires a cadence (weekly or monthly). Snapshot mode
    /// is a static point-in-time link.
    /// </remarks>
    public Task<ApiResult<ReportLinksResponseCreateReportLink, CreateReportLinkError>> CreateReportLinkAsResult(CreateReportLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/report-links"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportLinksResponseCreateReportLink>(),
            CreateReportLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List report share links
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportLinksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReportLinksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns report share links in the workspace, optionally filtered by mode
    /// (snapshot or live). The password hash is never returned, only a flag
    /// indicating if one is set.
    /// </remarks>
    public Task<ReportLinksResponse> ListReportLinks(ListReportLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/report-links"),
            [],
            [new Param("mode", request.Mode), new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportLinksResponse>(),
            ListReportLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List report share links
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportLinksResponse"/> of <see cref="ListReportLinksError"/> instance.</returns>
    /// <remarks>
    /// Returns report share links in the workspace, optionally filtered by mode
    /// (snapshot or live). The password hash is never returned, only a flag
    /// indicating if one is set.
    /// </remarks>
    public Task<ApiResult<ReportLinksResponse, ListReportLinksError>> ListReportLinksAsResult(ListReportLinksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/report-links"),
            [],
            [new Param("mode", request.Mode), new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportLinksResponse>(),
            ListReportLinksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a report share link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportLinksResponseRevokeReportLink"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeReportLinkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes a report share link, preventing further access via that URL.
    /// </remarks>
    public Task<ReportLinksResponseRevokeReportLink> RevokeReportLink(RevokeReportLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/report-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ReportLinksResponseRevokeReportLink>(),
            RevokeReportLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a report share link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportLinksResponseRevokeReportLink"/> of <see cref="RevokeReportLinkError"/> instance.</returns>
    /// <remarks>
    /// Revokes a report share link, preventing further access via that URL.
    /// </remarks>
    public Task<ApiResult<ReportLinksResponseRevokeReportLink, RevokeReportLinkError>> RevokeReportLinkAsResult(RevokeReportLinkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/report-links/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ReportLinksResponseRevokeReportLink>(),
            RevokeReportLinkError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
