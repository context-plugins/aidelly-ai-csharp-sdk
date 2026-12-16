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
using AidellyAi.Requests.PostApprovals;

namespace AidellyAi.Api;

/// <summary>
/// Team Approvals queue and audit events (#788). List pending posts, approve or
/// reject them, and read the audit trail. Requires <c>approvals:read</c> / <c>approvals:write</c>.
/// </summary>
public sealed class PostApprovals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PostApprovals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Approve or reject a pending post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostsApprovalsResponseActionPostApproval"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Owner / admin / designated approver only. <c>action</c> is <c>approve</c> or
    /// <c>reject</c>; <c>comment</c> is optional for both. Bulk variants accept
    /// <c>post_ids</c> (array) for queue-clearing. Rejecting returns the post to
    /// its author as an editable draft: <c>approval_status</c> becomes <c>rejected</c>
    /// with the comment as <c>rejection_reason</c>, the post keeps its schedule
    /// but never publishes until it is resubmitted and approved. (Before
    /// October 2026 a rejected post was also canceled.)
    /// </remarks>
    public Task<PostsApprovalsResponseActionPostApproval> ActionPostApproval(ActionPostApprovalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/approvals"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostsApprovalsResponseActionPostApproval>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Approve or reject a pending post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostsApprovalsResponseActionPostApproval"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Owner / admin / designated approver only. <c>action</c> is <c>approve</c> or
    /// <c>reject</c>; <c>comment</c> is optional for both. Bulk variants accept
    /// <c>post_ids</c> (array) for queue-clearing. Rejecting returns the post to
    /// its author as an editable draft: <c>approval_status</c> becomes <c>rejected</c>
    /// with the comment as <c>rejection_reason</c>, the post keeps its schedule
    /// but never publishes until it is resubmitted and approved. (Before
    /// October 2026 a rejected post was also canceled.)
    /// </remarks>
    public Task<ApiResult<PostsApprovalsResponseActionPostApproval, RawError>> ActionPostApprovalAsResult(ActionPostApprovalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/approvals"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostsApprovalsResponseActionPostApproval>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List posts pending approval for the current workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostsApprovalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns posts with <c>approval_status = pending</c>
    /// plus the viewer's role + canReview flag so the caller can render
    /// approve/reject controls only when appropriate.
    /// </remarks>
    public Task<PostsApprovalsResponse> ListPendingApprovals(ListPendingApprovalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/approvals"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostsApprovalsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List posts pending approval for the current workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostsApprovalsResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns posts with <c>approval_status = pending</c>
    /// plus the viewer's role + canReview flag so the caller can render
    /// approve/reject controls only when appropriate.
    /// </remarks>
    public Task<ApiResult<PostsApprovalsResponse, RawError>> ListPendingApprovalsAsResult(ListPendingApprovalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/approvals"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostsApprovalsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read the approval audit trail for a post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostsApprovalsEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the <c>post_approval_events</c> rows
    /// (<c>submitted</c>, <c>approved</c>, <c>rejected</c>, <c>returned_to_draft</c>,
    /// <c>commented</c>) for one post, oldest first.
    /// </remarks>
    public Task<PostsApprovalsEventsResponse> ListPostApprovalEvents(ListPostApprovalEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/approvals/{id}/events"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostsApprovalsEventsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read the approval audit trail for a post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostsApprovalsEventsResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns the <c>post_approval_events</c> rows
    /// (<c>submitted</c>, <c>approved</c>, <c>rejected</c>, <c>returned_to_draft</c>,
    /// <c>commented</c>) for one post, oldest first.
    /// </remarks>
    public Task<ApiResult<PostsApprovalsEventsResponse, RawError>> ListPostApprovalEventsAsResult(ListPostApprovalEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/approvals/{id}/events"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostsApprovalsEventsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
