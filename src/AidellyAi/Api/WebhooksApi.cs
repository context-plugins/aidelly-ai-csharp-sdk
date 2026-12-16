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
using AidellyAi.Requests.WebhooksApi;

namespace AidellyAi.Api;

public sealed class WebhooksApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WebhooksApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhookEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The response returns <c>webhook.secret</c> (generated unless you send <c>secret</c>). Each delivery is a POST with headers <c>x-aidelly-event</c>, <c>x-aidelly-event-id</c>, <c>x-aidelly-timestamp</c> (ISO-8601, new per attempt), and <c>x-aidelly-signature: sha256=</c>, an HMAC-SHA256 keyed with the secret over <c>${timestamp}.${rawBody}</c>. Verify against the raw body with a constant-time compare. No time window is enforced server-side; reject timestamps older than 5 minutes. Non-2xx responses are retried. Events: <c>post.created</c>, <c>post.scheduled</c>, <c>post.published</c>, <c>post.failed</c>, <c>post.canceled</c>, <c>inbox.item.created</c>, and <c>inbox.lead.captured</c>. <c>inbox.lead.captured</c> fires once per AI DM agent conversation, when the agent first collects an email or phone number; its <c>data</c> is <c>lead_id</c> (the conversation id, readable with GET /inbox/leads/{id}), <c>profile_id</c>, <c>platform</c>, <c>participant_id</c>, <c>participant_handle</c>, <c>stage</c>, <c>collected</c> (string fields) and <c>captured_at</c>. It never carries the conversation transcript, and its event id is stable per lead, so dedupe on <c>x-aidelly-event-id</c>.
    /// </remarks>
    public Task<WebhookEnvelope> CreateWebhook(CreateWebhookOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WebhookEnvelope>(),
            CreateWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhookEnvelope"/> of <see cref="CreateWebhookError"/> instance.</returns>
    /// <remarks>
    /// The response returns <c>webhook.secret</c> (generated unless you send <c>secret</c>). Each delivery is a POST with headers <c>x-aidelly-event</c>, <c>x-aidelly-event-id</c>, <c>x-aidelly-timestamp</c> (ISO-8601, new per attempt), and <c>x-aidelly-signature: sha256=</c>, an HMAC-SHA256 keyed with the secret over <c>${timestamp}.${rawBody}</c>. Verify against the raw body with a constant-time compare. No time window is enforced server-side; reject timestamps older than 5 minutes. Non-2xx responses are retried. Events: <c>post.created</c>, <c>post.scheduled</c>, <c>post.published</c>, <c>post.failed</c>, <c>post.canceled</c>, <c>inbox.item.created</c>, and <c>inbox.lead.captured</c>. <c>inbox.lead.captured</c> fires once per AI DM agent conversation, when the agent first collects an email or phone number; its <c>data</c> is <c>lead_id</c> (the conversation id, readable with GET /inbox/leads/{id}), <c>profile_id</c>, <c>platform</c>, <c>participant_id</c>, <c>participant_handle</c>, <c>stage</c>, <c>collected</c> (string fields) and <c>captured_at</c>. It never carries the conversation transcript, and its event id is stable per lead, so dedupe on <c>x-aidelly-event-id</c>.
    /// </remarks>
    public Task<ApiResult<WebhookEnvelope, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WebhookEnvelope>(),
            CreateWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWebhookError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a webhook subscription by ID.
    /// </remarks>
    public Task<UsageEnvelope> DeleteWebhook(DeleteWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            DeleteWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete webhook subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="DeleteWebhookError"/> instance.</returns>
    /// <remarks>
    /// Delete a webhook subscription by ID.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, DeleteWebhookError>> DeleteWebhookAsResult(DeleteWebhookRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            DeleteWebhookError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook delivery attempts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WebhooksDeliveriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhookDeliveriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivery history for one webhook subscription, newest first.
    /// <para>
    /// <c>status</c> values:
    /// </para>
    /// <para>
    /// - <c>pending</c> — queued, not yet attempted
    /// - <c>delivered</c> — a 2xx was received
    /// - <c>failed</c> — will be retried; <c>next_attempt_at</c> is when
    /// - <c>dead_letter</c> — retries exhausted, or the webhook was disabled or
    /// deleted. These are never retried again.
    /// </para>
    /// <para>
    /// Cursor-paginated — see docs/public-api/pagination.md.
    /// </para>
    /// </remarks>
    public Task<WebhooksDeliveriesResponse> ListWebhookDeliveries(ListWebhookDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("status", request.Status),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhooksDeliveriesResponse>(),
            ListWebhookDeliveriesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook delivery attempts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WebhooksDeliveriesResponse"/> of <see cref="ListWebhookDeliveriesError"/> instance.</returns>
    /// <remarks>
    /// Delivery history for one webhook subscription, newest first.
    /// <para>
    /// <c>status</c> values:
    /// </para>
    /// <para>
    /// - <c>pending</c> — queued, not yet attempted
    /// - <c>delivered</c> — a 2xx was received
    /// - <c>failed</c> — will be retried; <c>next_attempt_at</c> is when
    /// - <c>dead_letter</c> — retries exhausted, or the webhook was disabled or
    /// deleted. These are never retried again.
    /// </para>
    /// <para>
    /// Cursor-paginated — see docs/public-api/pagination.md.
    /// </para>
    /// </remarks>
    public Task<ApiResult<WebhooksDeliveriesResponse, ListWebhookDeliveriesError>> ListWebhookDeliveriesAsResult(ListWebhookDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("status", request.Status),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WebhooksDeliveriesResponse>(),
            ListWebhookDeliveriesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWebhooksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List webhook subscriptions for post lifecycle and inbox events.
    /// </remarks>
    public Task<UsageEnvelope> ListWebhooks(ListWebhooksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/webhooks"),
            [],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListWebhooksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook subscriptions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="ListWebhooksError"/> instance.</returns>
    /// <remarks>
    /// List webhook subscriptions for post lifecycle and inbox events.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, ListWebhooksError>> ListWebhooksAsResult(ListWebhooksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/webhooks"),
            [],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListWebhooksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
