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
using AidellyAi.Requests.Activity;

namespace AidellyAi.Api;

/// <summary>
/// Workspace activity audit trail (#2005). Read-only access to historical events.
/// Requires <c>activity:read</c> scope.
/// </summary>
public sealed class Activity
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Activity(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List workspace activity audit trail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActivityListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListActivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns workspace activity events with optional filtering.
    /// Uses cursor-based pagination; <c>limit</c> is 1–100 (default 50).
    /// <para>
    /// Filters:
    /// - <c>action</c>: Exact match on activity action (e.g., "post_created", "member_added").
    /// - <c>actor_type</c>: Filter by actor type (user, system, api, automation).
    /// - <c>since</c>: ISO 8601 timestamp; returns events at or after this time.
    /// - <c>until</c>: ISO 8601 timestamp; returns events at or before this time.
    /// - <c>cursor</c>: Opaque pagination cursor (omit on first request).
    /// - <c>limit</c>: Page size (1–100, default 50).
    /// </para>
    /// <para>
    /// Note: Response excludes <c>before_state</c> and <c>after_state</c> fields (PII/security risk).
    /// The audit trail is metadata-only; detailed state changes require a separate design.
    /// </para>
    /// </remarks>
    public Task<ActivityListEnvelope> ListActivity(ListActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/activity"),
            [],
            [
                new Param("action", request.Action),
                new Param("actor_type", request.ActorType),
                new Param("since", request.Since?.ToIso8601()),
                new Param("until", request.Until?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActivityListEnvelope>(),
            ListActivityError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace activity audit trail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ActivityListEnvelope"/> of <see cref="ListActivityError"/> instance.</returns>
    /// <remarks>
    /// Returns workspace activity events with optional filtering.
    /// Uses cursor-based pagination; <c>limit</c> is 1–100 (default 50).
    /// <para>
    /// Filters:
    /// - <c>action</c>: Exact match on activity action (e.g., "post_created", "member_added").
    /// - <c>actor_type</c>: Filter by actor type (user, system, api, automation).
    /// - <c>since</c>: ISO 8601 timestamp; returns events at or after this time.
    /// - <c>until</c>: ISO 8601 timestamp; returns events at or before this time.
    /// - <c>cursor</c>: Opaque pagination cursor (omit on first request).
    /// - <c>limit</c>: Page size (1–100, default 50).
    /// </para>
    /// <para>
    /// Note: Response excludes <c>before_state</c> and <c>after_state</c> fields (PII/security risk).
    /// The audit trail is metadata-only; detailed state changes require a separate design.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ActivityListEnvelope, ListActivityError>> ListActivityAsResult(ListActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/activity"),
            [],
            [
                new Param("action", request.Action),
                new Param("actor_type", request.ActorType),
                new Param("since", request.Since?.ToIso8601()),
                new Param("until", request.Until?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActivityListEnvelope>(),
            ListActivityError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
