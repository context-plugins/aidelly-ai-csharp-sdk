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
using AidellyAi.Requests.Workspaces;

namespace AidellyAi.Api;

public sealed class Workspaces
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Workspaces(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new workspace owned by the API key owner. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesResponse> CreateWorkspace(CreateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesResponse>(),
            CreateWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesResponse"/> of <see cref="CreateWorkspaceError"/> instance.</returns>
    /// <remarks>
    /// Create a new workspace owned by the API key owner. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesResponse, CreateWorkspaceError>> CreateWorkspaceAsResult(CreateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesResponse>(),
            CreateWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesResponseDeleteWorkspace"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Soft-delete a workspace. confirm_name has to match the workspace name exactly. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesResponseDeleteWorkspace> DeleteWorkspace(DeleteWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("confirm_name", request.ConfirmName), new Param("reason", request.Reason)],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesResponseDeleteWorkspace>(),
            DeleteWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesResponseDeleteWorkspace"/> of <see cref="DeleteWorkspaceError"/> instance.</returns>
    /// <remarks>
    /// Soft-delete a workspace. confirm_name has to match the workspace name exactly. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesResponseDeleteWorkspace, DeleteWorkspaceError>> DeleteWorkspaceAsResult(DeleteWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("confirm_name", request.ConfirmName), new Param("reason", request.Reason)],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesResponseDeleteWorkspace>(),
            DeleteWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get cross-workspace agency metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgencyOverviewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgencyOverviewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns aggregated metrics across every workspace the caller may see —
    /// the same data as the in-app agency Command Center: today's queue (with
    /// the next upcoming post), failures from the last 24 hours (with error
    /// codes and timestamps), pending approvals (content + team), inbox backlog
    /// split into comments and DMs, and credit burn for the current UTC
    /// calendar month.
    /// <para>
    /// Eligibility matches the dashboard: Agency-plan owners see their owned
    /// workspaces; workspace admins qualify only when they administer more
    /// than one workspace under an Agency-plan owner. Other callers get 403.
    /// Requires a workspace-UNSCOPED API key (400 otherwise).
    /// </para>
    /// </remarks>
    public Task<AgencyOverviewResponse> GetAgencyOverview(GetAgencyOverviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/agency/overview"),
            [],
            [new Param("tz", request.Tz)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AgencyOverviewResponse>(),
            GetAgencyOverviewError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get cross-workspace agency metrics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AgencyOverviewResponse"/> of <see cref="GetAgencyOverviewError"/> instance.</returns>
    /// <remarks>
    /// Returns aggregated metrics across every workspace the caller may see —
    /// the same data as the in-app agency Command Center: today's queue (with
    /// the next upcoming post), failures from the last 24 hours (with error
    /// codes and timestamps), pending approvals (content + team), inbox backlog
    /// split into comments and DMs, and credit burn for the current UTC
    /// calendar month.
    /// <para>
    /// Eligibility matches the dashboard: Agency-plan owners see their owned
    /// workspaces; workspace admins qualify only when they administer more
    /// than one workspace under an Agency-plan owner. Other callers get 403.
    /// Requires a workspace-UNSCOPED API key (400 otherwise).
    /// </para>
    /// </remarks>
    public Task<ApiResult<AgencyOverviewResponse, GetAgencyOverviewError>> GetAgencyOverviewAsResult(GetAgencyOverviewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/agency/overview"),
            [],
            [new Param("tz", request.Tz)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AgencyOverviewResponse>(),
            GetAgencyOverviewError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesResponseGetWorkspace"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read one workspace the API key can access. Read-only.
    /// </remarks>
    public Task<WorkspacesResponseGetWorkspace> GetWorkspace(GetWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesResponseGetWorkspace>(),
            GetWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesResponseGetWorkspace"/> of <see cref="GetWorkspaceError"/> instance.</returns>
    /// <remarks>
    /// Read one workspace the API key can access. Read-only.
    /// </remarks>
    public Task<ApiResult<WorkspacesResponseGetWorkspace, GetWorkspaceError>> GetWorkspaceAsResult(GetWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesResponseGetWorkspace>(),
            GetWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invite a workspace member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesInvitationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InviteWorkspaceMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Invite a member or client to a workspace. Returns the invitation URL and, by default, emails the invitation to the invitee; send_email=false creates the invitation without sending the email. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesInvitationsResponse> InviteWorkspaceMember(InviteWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/invitations"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesInvitationsResponse>(),
            InviteWorkspaceMemberError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invite a workspace member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesInvitationsResponse"/> of <see cref="InviteWorkspaceMemberError"/> instance.</returns>
    /// <remarks>
    /// Invite a member or client to a workspace. Returns the invitation URL and, by default, emails the invitation to the invitee; send_email=false creates the invitation without sending the email. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesInvitationsResponse, InviteWorkspaceMemberError>> InviteWorkspaceMemberAsResult(InviteWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/invitations"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesInvitationsResponse>(),
            InviteWorkspaceMemberError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesMembersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkspaceMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List a workspace's active members and pending invitations. Read-only.
    /// </remarks>
    public Task<WorkspacesMembersResponse> ListWorkspaceMembers(ListWorkspaceMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/members"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesMembersResponse>(),
            ListWorkspaceMembersError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesMembersResponse"/> of <see cref="ListWorkspaceMembersError"/> instance.</returns>
    /// <remarks>
    /// List a workspace's active members and pending invitations. Read-only.
    /// </remarks>
    public Task<ApiResult<WorkspacesMembersResponse, ListWorkspaceMembersError>> ListWorkspaceMembersAsResult(ListWorkspaceMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/members"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesMembersResponse>(),
            ListWorkspaceMembersError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List accessible workspaces
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkspacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns workspace IDs available to this API key.
    /// <para>
    /// Use the returned <c>id</c> as <c>x-aidelly-workspace-id</c> or MCP <c>workspace_id</c>
    /// before creating posts when the account has multiple workspaces.
    /// </para>
    /// </remarks>
    public Task<WorkspacesEnvelope> ListWorkspaces(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesEnvelope>(),
            ListWorkspacesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List accessible workspaces
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesEnvelope"/> of <see cref="ListWorkspacesError"/> instance.</returns>
    /// <remarks>
    /// Returns workspace IDs available to this API key.
    /// <para>
    /// Use the returned <c>id</c> as <c>x-aidelly-workspace-id</c> or MCP <c>workspace_id</c>
    /// before creating posts when the account has multiple workspaces.
    /// </para>
    /// </remarks>
    public Task<ApiResult<WorkspacesEnvelope, ListWorkspacesError>> ListWorkspacesAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesEnvelope>(),
            ListWorkspacesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a workspace member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesMembersResponseRemoveWorkspaceMember"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveWorkspaceMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a member from a workspace, ending their access to it. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesMembersResponseRemoveWorkspaceMember> RemoveWorkspaceMember(RemoveWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/members"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("user_id", request.UserId)],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesMembersResponseRemoveWorkspaceMember>(),
            RemoveWorkspaceMemberError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove a workspace member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesMembersResponseRemoveWorkspaceMember"/> of <see cref="RemoveWorkspaceMemberError"/> instance.</returns>
    /// <remarks>
    /// Remove a member from a workspace, ending their access to it. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesMembersResponseRemoveWorkspaceMember, RemoveWorkspaceMemberError>> RemoveWorkspaceMemberAsResult(RemoveWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/members"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("user_id", request.UserId)],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspacesMembersResponseRemoveWorkspaceMember>(),
            RemoveWorkspaceMemberError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a workspace invitation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesInvitationsResponseRevokeWorkspaceInvitation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeWorkspaceInvitationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revoke a pending workspace invitation so it can no longer be accepted. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesInvitationsResponseRevokeWorkspaceInvitation> RevokeWorkspaceInvitation(RevokeWorkspaceInvitationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/invitations"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesInvitationsResponseRevokeWorkspaceInvitation>(),
            RevokeWorkspaceInvitationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a workspace invitation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesInvitationsResponseRevokeWorkspaceInvitation"/> of <see cref="RevokeWorkspaceInvitationError"/> instance.</returns>
    /// <remarks>
    /// Revoke a pending workspace invitation so it can no longer be accepted. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesInvitationsResponseRevokeWorkspaceInvitation, RevokeWorkspaceInvitationError>> RevokeWorkspaceInvitationAsResult(RevokeWorkspaceInvitationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/invitations"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesInvitationsResponseRevokeWorkspaceInvitation>(),
            RevokeWorkspaceInvitationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesResponseUpdateWorkspace"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a workspace's name, archive state, kind, or mode. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesResponseUpdateWorkspace> UpdateWorkspace(UpdateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesResponseUpdateWorkspace>(),
            UpdateWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesResponseUpdateWorkspace"/> of <see cref="UpdateWorkspaceError"/> instance.</returns>
    /// <remarks>
    /// Update a workspace's name, archive state, kind, or mode. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesResponseUpdateWorkspace, UpdateWorkspaceError>> UpdateWorkspaceAsResult(UpdateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesResponseUpdateWorkspace>(),
            UpdateWorkspaceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a workspace member role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspacesMembersResponseUpdateWorkspaceMember"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspaceMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Change a workspace member's role, which changes what they can access. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WorkspacesMembersResponseUpdateWorkspaceMember> UpdateWorkspaceMember(UpdateWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/workspaces/{workspaceId}/members"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesMembersResponseUpdateWorkspaceMember>(),
            UpdateWorkspaceMemberError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a workspace member role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WorkspacesMembersResponseUpdateWorkspaceMember"/> of <see cref="UpdateWorkspaceMemberError"/> instance.</returns>
    /// <remarks>
    /// Change a workspace member's role, which changes what they can access. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WorkspacesMembersResponseUpdateWorkspaceMember, UpdateWorkspaceMemberError>> UpdateWorkspaceMemberAsResult(UpdateWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/workspaces/{workspaceId}/members"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspacesMembersResponseUpdateWorkspaceMember>(),
            UpdateWorkspaceMemberError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
