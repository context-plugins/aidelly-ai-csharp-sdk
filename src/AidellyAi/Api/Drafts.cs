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
using AidellyAi.Requests.Drafts;

namespace AidellyAi.Api;

/// <summary>
/// Post drafts — work-in-progress content saved for later composition.
/// Drafts are never published; they exist solely for planning and editing.
/// Use the <c>draft_planned_for</c> field to position drafts on the content calendar.
/// Requires <c>drafts:read</c> or <c>drafts:write</c> scopes.
/// </summary>
public sealed class Drafts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Drafts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DraftEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDraftError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new draft in the workspace. Drafts are never published.
    /// The <c>draft_planned_for</c> field is optional and positions the draft on the
    /// content calendar without scheduling it.
    /// <para>
    /// Existing API keys need the new <c>drafts:write</c> scope added to gain draft access;
    /// no implicit grant occurs when new scopes are added to the registry.
    /// </para>
    /// </remarks>
    public Task<DraftEnvelope> CreateDraft(CreateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/drafts"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DraftEnvelope>(),
            CreateDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DraftEnvelope"/> of <see cref="CreateDraftError"/> instance.</returns>
    /// <remarks>
    /// Creates a new draft in the workspace. Drafts are never published.
    /// The <c>draft_planned_for</c> field is optional and positions the draft on the
    /// content calendar without scheduling it.
    /// <para>
    /// Existing API keys need the new <c>drafts:write</c> scope added to gain draft access;
    /// no implicit grant occurs when new scopes are added to the registry.
    /// </para>
    /// </remarks>
    public Task<ApiResult<DraftEnvelope, CreateDraftError>> CreateDraftAsResult(CreateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/drafts"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DraftEnvelope>(),
            CreateDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericDeleteResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDraftError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a draft by ID. Returns 404 if the draft does not exist or
    /// belongs to a different workspace.
    /// </remarks>
    public Task<GenericDeleteResponse> DeleteDraft(DeleteDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/drafts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<GenericDeleteResponse>(),
            DeleteDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericDeleteResponse"/> of <see cref="DeleteDraftError"/> instance.</returns>
    /// <remarks>
    /// Deletes a draft by ID. Returns 404 if the draft does not exist or
    /// belongs to a different workspace.
    /// </remarks>
    public Task<ApiResult<GenericDeleteResponse, DeleteDraftError>> DeleteDraftAsResult(DeleteDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/drafts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<GenericDeleteResponse>(),
            DeleteDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a single draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DraftEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDraftError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a draft by ID. Returns 404 if the draft does not exist or
    /// belongs to a different workspace.
    /// </remarks>
    public Task<DraftEnvelope> GetDraft(GetDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/drafts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DraftEnvelope>(),
            GetDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a single draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DraftEnvelope"/> of <see cref="GetDraftError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a draft by ID. Returns 404 if the draft does not exist or
    /// belongs to a different workspace.
    /// </remarks>
    public Task<ApiResult<DraftEnvelope, GetDraftError>> GetDraftAsResult(GetDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/drafts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DraftEnvelope>(),
            GetDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace drafts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DraftListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDraftsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns drafts in the workspace with optional filtering by platform.
    /// Drafts are work-in-progress content that never publish; they exist solely
    /// for planning and editing. Use offset pagination (limit ≤ 100, default 25).
    /// <para>
    /// Existing API keys need the new <c>drafts:read</c> scope added to gain draft access;
    /// no implicit grant occurs when new scopes are added to the registry.
    /// </para>
    /// <para>
    /// Filters:
    /// - <c>platform</c>: Single platform name to filter by (e.g., "twitter").
    /// - <c>limit</c>: Page size (1–100, default 25).
    /// - <c>offset</c>: Pagination offset (≥ 0, default 0).
    /// </para>
    /// </remarks>
    public Task<DraftListEnvelope> ListDrafts(ListDraftsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/drafts"),
            [],
            [
                new Param("platform", request.Platform),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DraftListEnvelope>(),
            ListDraftsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace drafts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DraftListEnvelope"/> of <see cref="ListDraftsError"/> instance.</returns>
    /// <remarks>
    /// Returns drafts in the workspace with optional filtering by platform.
    /// Drafts are work-in-progress content that never publish; they exist solely
    /// for planning and editing. Use offset pagination (limit ≤ 100, default 25).
    /// <para>
    /// Existing API keys need the new <c>drafts:read</c> scope added to gain draft access;
    /// no implicit grant occurs when new scopes are added to the registry.
    /// </para>
    /// <para>
    /// Filters:
    /// - <c>platform</c>: Single platform name to filter by (e.g., "twitter").
    /// - <c>limit</c>: Page size (1–100, default 25).
    /// - <c>offset</c>: Pagination offset (≥ 0, default 0).
    /// </para>
    /// </remarks>
    public Task<ApiResult<DraftListEnvelope, ListDraftsError>> ListDraftsAsResult(ListDraftsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/drafts"),
            [],
            [
                new Param("platform", request.Platform),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DraftListEnvelope>(),
            ListDraftsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DraftEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDraftError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing draft. All fields are optional; unset fields are unchanged.
    /// Setting <c>draft_planned_for</c> to null clears the planned date.
    /// <para>
    /// Drafts are never published, even when updated.
    /// </para>
    /// </remarks>
    public Task<DraftEnvelope> UpdateDraft(UpdateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/drafts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DraftEnvelope>(),
            UpdateDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a draft
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DraftEnvelope"/> of <see cref="UpdateDraftError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing draft. All fields are optional; unset fields are unchanged.
    /// Setting <c>draft_planned_for</c> to null clears the planned date.
    /// <para>
    /// Drafts are never published, even when updated.
    /// </para>
    /// </remarks>
    public Task<ApiResult<DraftEnvelope, UpdateDraftError>> UpdateDraftAsResult(UpdateDraftRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/drafts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DraftEnvelope>(),
            UpdateDraftError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
