using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Errors;
using AidellyAi.Models;
using AidellyAi.Requests.Inbox;

namespace AidellyAi.Api;

public sealed class Inbox
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Inbox(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create inbox automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateInboxAutomationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Requires a workspace-scoped API key (or the X-Aidelly-Workspace-Id header). <c>platform</c> is optional and is derived from the selected account; supplying one that disagrees with the account is rejected. The account must be an Instagram account or Facebook Page the workspace has connected and not hidden via its sub-account allowlist.
    /// </remarks>
    public Task<UsageEnvelope> CreateInboxAutomation(CreateInboxAutomationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/automations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            CreateInboxAutomationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create inbox automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="CreateInboxAutomationError"/> instance.</returns>
    /// <remarks>
    /// Requires a workspace-scoped API key (or the X-Aidelly-Workspace-Id header). <c>platform</c> is optional and is derived from the selected account; supplying one that disagrees with the account is rejected. The account must be an Instagram account or Facebook Page the workspace has connected and not hidden via its sub-account allowlist.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, CreateInboxAutomationError>> CreateInboxAutomationAsResult(CreateInboxAutomationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/automations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            CreateInboxAutomationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete inbox automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInboxAutomationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an inbox automatic reply rule by id. Removes its configuration so the rule no longer handles future triggers; returns the deletion result. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<UsageEnvelope> DeleteInboxAutomation(DeleteInboxAutomationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/automations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            DeleteInboxAutomationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete inbox automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="DeleteInboxAutomationError"/> instance.</returns>
    /// <remarks>
    /// Delete an inbox automatic reply rule by id. Removes its configuration so the rule no longer handles future triggers; returns the deletion result. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, DeleteInboxAutomationError>> DeleteInboxAutomationAsResult(DeleteInboxAutomationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/automations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            DeleteInboxAutomationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate AI reply draft for inbox item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DraftInboxReplyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generate an AI reply draft for an inbox item by id. Returns suggested reply text and attempts to save it on the item, replacing any earlier AI draft. Spends AI credits. Sends nothing; aidelly_reply_to_inbox_item sends a reply. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<UsageEnvelope> DraftInboxReply(DraftInboxReplyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/items/{id}/ai-draft"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            DraftInboxReplyError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate AI reply draft for inbox item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="DraftInboxReplyError"/> instance.</returns>
    /// <remarks>
    /// Generate an AI reply draft for an inbox item by id. Returns suggested reply text and attempts to save it on the item, replacing any earlier AI draft. Spends AI credits. Sends nothing; aidelly_reply_to_inbox_item sends a reply. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, DraftInboxReplyError>> DraftInboxReplyAsResult(DraftInboxReplyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/items/{id}/ai-draft"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            DraftInboxReplyError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an AI DM agent lead
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInboxLeadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One lead by id (the agent conversation id, as returned by the list and by the <c>inbox.lead.captured</c> webhook's <c>data.lead_id</c>). Same fields and access rules as the list. A conversation in another workspace or without a captured lead returns 404. Never the transcript or summary.
    /// </remarks>
    public Task<UsageEnvelope> GetInboxLead(GetInboxLeadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/leads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetInboxLeadError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an AI DM agent lead
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="GetInboxLeadError"/> instance.</returns>
    /// <remarks>
    /// One lead by id (the agent conversation id, as returned by the list and by the <c>inbox.lead.captured</c> webhook's <c>data.lead_id</c>). Same fields and access rules as the list. A conversation in another workspace or without a captured lead returns 404. Never the transcript or summary.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, GetInboxLeadError>> GetInboxLeadAsResult(GetInboxLeadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/leads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetInboxLeadError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List inbox automations
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInboxAutomationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List configured social inbox automation rules for the selected workspace, including their trigger and response settings. Reading rules does not enable them or send messages.
    /// </remarks>
    public Task<UsageEnvelope> ListInboxAutomations(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/automations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListInboxAutomationsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List inbox automations
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="ListInboxAutomationsError"/> instance.</returns>
    /// <remarks>
    /// List configured social inbox automation rules for the selected workspace, including their trigger and response settings. Reading rules does not enable them or send messages.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, ListInboxAutomationsError>> ListInboxAutomationsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/automations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListInboxAutomationsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List inbox items
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInboxItemsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List social inbox messages and comments available in the selected workspace. Returns inbox items for triage or selecting an item to reply to; follow next_cursor for additional pages. Does not send replies.
    /// </remarks>
    public Task<UsageEnvelope> ListInboxItems(ListInboxItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/items"),
            [],
            [new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListInboxItemsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List inbox items
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="ListInboxItemsError"/> instance.</returns>
    /// <remarks>
    /// List social inbox messages and comments available in the selected workspace. Returns inbox items for triage or selecting an item to reply to; follow next_cursor for additional pages. Does not send replies.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, ListInboxItemsError>> ListInboxItemsAsResult(ListInboxItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/items"),
            [],
            [new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListInboxItemsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AI DM agent leads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInboxLeadsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leads the AI DM agent captured: one per agent conversation whose <c>lead_captured_at</c> is set (the first email or phone number the agent collected). Newest capture first. Each item carries <c>id</c> (the agent conversation id), <c>profile_id</c>, <c>platform</c>, <c>platform_account_id</c>, <c>participant</c> (<c>id</c>, <c>handle</c>), <c>stage</c>, <c>status</c>, <c>status_reason</c>, <c>collected</c> (string fields such as <c>email</c>, <c>phone</c>, <c>name</c> and the agent profile's custom fields), <c>captured_at</c>, <c>last_inbound_at</c>, <c>created_at</c> and <c>updated_at</c>. Never the conversation transcript or summary. Needs a workspace in scope (workspace-scoped key or <c>X-Aidelly-Workspace-Id</c>) and an owner, admin or member role; the client role gets 403 because leads are personal data. Returns an empty page while the AI DM agent is not enabled.
    /// </remarks>
    public Task<UsageEnvelope> ListInboxLeads(ListInboxLeadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/leads"),
            [],
            [
                new Param("stage", request.Stage),
                new Param("since", request.Since?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListInboxLeadsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AI DM agent leads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="ListInboxLeadsError"/> instance.</returns>
    /// <remarks>
    /// Leads the AI DM agent captured: one per agent conversation whose <c>lead_captured_at</c> is set (the first email or phone number the agent collected). Newest capture first. Each item carries <c>id</c> (the agent conversation id), <c>profile_id</c>, <c>platform</c>, <c>platform_account_id</c>, <c>participant</c> (<c>id</c>, <c>handle</c>), <c>stage</c>, <c>status</c>, <c>status_reason</c>, <c>collected</c> (string fields such as <c>email</c>, <c>phone</c>, <c>name</c> and the agent profile's custom fields), <c>captured_at</c>, <c>last_inbound_at</c>, <c>created_at</c> and <c>updated_at</c>. Never the conversation transcript or summary. Needs a workspace in scope (workspace-scoped key or <c>X-Aidelly-Workspace-Id</c>) and an owner, admin or member role; the client role gets 403 because leads are personal data. Returns an empty page while the AI DM agent is not enabled.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, ListInboxLeadsError>> ListInboxLeadsAsResult(ListInboxLeadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/leads"),
            [],
            [
                new Param("stage", request.Stage),
                new Param("since", request.Since?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListInboxLeadsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Respond to inbox item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RespondInboxItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send a reply to the message, comment or review behind an inbox item, with the reply text in body.message. Sends through the connected account on Instagram (DMs and comments), Mastodon and Google Business Profile reviews; on other platforms the item is marked handled and nothing is sent (sent: false), and an empty message also sends nothing. Returns the sent status and the provider message id when available. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<UsageEnvelope> RespondInboxItem(RespondInboxItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/items/{id}/respond"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            RespondInboxItemError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Respond to inbox item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="RespondInboxItemError"/> instance.</returns>
    /// <remarks>
    /// Send a reply to the message, comment or review behind an inbox item, with the reply text in body.message. Sends through the connected account on Instagram (DMs and comments), Mastodon and Google Business Profile reviews; on other platforms the item is marked handled and nothing is sent (sent: false), and an empty message also sends nothing. Returns the sent status and the provider message id when available. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, RespondInboxItemError>> RespondInboxItemAsResult(RespondInboxItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/items/{id}/respond"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            RespondInboxItemError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update inbox automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateInboxAutomationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every field is optional; supply at least one. Changing <c>platformAccountId</c> requires a workspace-scoped API key (or the X-Aidelly-Workspace-Id header), moves the stored <c>platform</c> to the selected account's platform, and clears Instagram-only fields when the rule moves onto a Facebook Page.
    /// </remarks>
    public Task<UsageEnvelope> UpdateInboxAutomation(UpdateInboxAutomationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/inbox/automations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            UpdateInboxAutomationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update inbox automation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="UpdateInboxAutomationError"/> instance.</returns>
    /// <remarks>
    /// Every field is optional; supply at least one. Changing <c>platformAccountId</c> requires a workspace-scoped API key (or the X-Aidelly-Workspace-Id header), moves the stored <c>platform</c> to the selected account's platform, and clears Instagram-only fields when the rule moves onto a Facebook Page.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, UpdateInboxAutomationError>> UpdateInboxAutomationAsResult(UpdateInboxAutomationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/inbox/automations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            UpdateInboxAutomationError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
