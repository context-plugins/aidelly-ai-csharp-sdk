using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.ErrorResponse;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Models;
using AidellyAi.Requests.ApprovalSettings;

namespace AidellyAi.Api;

/// <summary>
/// Workspace approval gate settings — the "require member approval"
/// toggle that drives the Team Approvals queue. Public API preview.
/// </summary>
public sealed class ApprovalSettings
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ApprovalSettings(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get the workspace's approval settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesApprovalSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read the workspace's approval settings for member submissions and owner review. Read-only.
    /// </remarks>
    public Task<WorkspacesApprovalSettingsResponse> GetApprovalSettings(GetApprovalSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/approval-settings"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesApprovalSettingsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the workspace's approval settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesApprovalSettingsResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Read the workspace's approval settings for member submissions and owner review. Read-only.
    /// </remarks>
    public Task<ApiResult<WorkspacesApprovalSettingsResponse, RawError>> GetApprovalSettingsAsResult(GetApprovalSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/approval-settings"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesApprovalSettingsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the workspace's approval settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesApprovalSettingsResponseUpdateApprovalSettings"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Workspace settings editors may update team approval
    /// fields. Only the workspace owner may update <c>requireOwnerReview</c>.
    /// </remarks>
    public Task<WorkspacesApprovalSettingsResponseUpdateApprovalSettings> UpdateApprovalSettings(UpdateApprovalSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/approval-settings"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesApprovalSettingsResponseUpdateApprovalSettings>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the workspace's approval settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesApprovalSettingsResponseUpdateApprovalSettings"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Workspace settings editors may update team approval
    /// fields. Only the workspace owner may update <c>requireOwnerReview</c>.
    /// </remarks>
    public Task<ApiResult<WorkspacesApprovalSettingsResponseUpdateApprovalSettings, RawError>> UpdateApprovalSettingsAsResult(UpdateApprovalSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/approval-settings"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesApprovalSettingsResponseUpdateApprovalSettings>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
