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
using AidellyAi.Requests.Analytics;

namespace AidellyAi.Api;

public sealed class Analytics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Analytics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get analytics summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAnalyticsSummaryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get aggregated analytics summary for a workspace. Workspace context is required
    /// (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// Metrics are aggregated across all connected accounts in the workspace.
    /// </remarks>
    public Task<UsageEnvelope> GetAnalyticsSummary(GetAnalyticsSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics/summary"),
            [],
            [
                new Param("timeframe", request.Timeframe),
                new Param("startDate", request.StartDate?.ToDate()),
                new Param("endDate", request.EndDate?.ToDate()),
                new Param("includeInsights", request.IncludeInsights),
                new Param("includeActivity", request.IncludeActivity),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetAnalyticsSummaryError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get analytics summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="GetAnalyticsSummaryError"/> instance.</returns>
    /// <remarks>
    /// Get aggregated analytics summary for a workspace. Workspace context is required
    /// (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// Metrics are aggregated across all connected accounts in the workspace.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, GetAnalyticsSummaryError>> GetAnalyticsSummaryAsResult(GetAnalyticsSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics/summary"),
            [],
            [
                new Param("timeframe", request.Timeframe),
                new Param("startDate", request.StartDate?.ToDate()),
                new Param("endDate", request.EndDate?.ToDate()),
                new Param("includeInsights", request.IncludeInsights),
                new Param("includeActivity", request.IncludeActivity),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetAnalyticsSummaryError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get unified analytics rows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAnalyticsUnifiedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetch unified analytics rows (mart + live provider data) for a workspace.
    /// X data is never read live here; it comes from the last in-app refresh or nightly run.
    /// Workspace context is required (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// Each row represents metrics for a post/account on a specific date.
    /// Date parameters must be ISO dates (YYYY-MM-DD); full ISO timestamps are rejected.
    /// </remarks>
    public Task<UsageEnvelope> GetAnalyticsUnified(GetAnalyticsUnifiedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics/unified"),
            [],
            [
                new Param("from", request.From.ToDate()),
                new Param("to", request.To.ToDate()),
                new Param("platforms", request.Platforms),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetAnalyticsUnifiedError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get unified analytics rows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="GetAnalyticsUnifiedError"/> instance.</returns>
    /// <remarks>
    /// Fetch unified analytics rows (mart + live provider data) for a workspace.
    /// X data is never read live here; it comes from the last in-app refresh or nightly run.
    /// Workspace context is required (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// Each row represents metrics for a post/account on a specific date.
    /// Date parameters must be ISO dates (YYYY-MM-DD); full ISO timestamps are rejected.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, GetAnalyticsUnifiedError>> GetAnalyticsUnifiedAsResult(GetAnalyticsUnifiedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics/unified"),
            [],
            [
                new Param("from", request.From.ToDate()),
                new Param("to", request.To.ToDate()),
                new Param("platforms", request.Platforms),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetAnalyticsUnifiedError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List analytics insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnalyticsInsightsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List AI-generated analytics insights for a workspace. Workspace context is required
    /// (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// Insights are only available after generation (via POST /analytics/insights or in-app).
    /// </remarks>
    public Task<UsageEnvelope> ListAnalyticsInsights(ListAnalyticsInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics/insights"),
            [],
            [
                new Param("platforms", request.Platforms),
                new Param("limit", request.Limit),
                new Param("type", request.Type),
                new Param("dismissed", request.Dismissed),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListAnalyticsInsightsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List analytics insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="ListAnalyticsInsightsError"/> instance.</returns>
    /// <remarks>
    /// List AI-generated analytics insights for a workspace. Workspace context is required
    /// (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// Insights are only available after generation (via POST /analytics/insights or in-app).
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, ListAnalyticsInsightsError>> ListAnalyticsInsightsAsResult(ListAnalyticsInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics/insights"),
            [],
            [
                new Param("platforms", request.Platforms),
                new Param("limit", request.Limit),
                new Param("type", request.Type),
                new Param("dismissed", request.Dismissed),
                new Param("cursor", request.Cursor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListAnalyticsInsightsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate analytics insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegenerateAnalyticsInsightsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Trigger AI-powered analytics insights generation for a workspace.
    /// Workspace context is required (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// </remarks>
    public Task<UsageEnvelope> RegenerateAnalyticsInsights(RegenerateAnalyticsInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics/insights"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            RegenerateAnalyticsInsightsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate analytics insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="RegenerateAnalyticsInsightsError"/> instance.</returns>
    /// <remarks>
    /// Trigger AI-powered analytics insights generation for a workspace.
    /// Workspace context is required (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, RegenerateAnalyticsInsightsError>> RegenerateAnalyticsInsightsAsResult(RegenerateAnalyticsInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics/insights"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            RegenerateAnalyticsInsightsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Apply analytics insight action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAnalyticsInsightError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Perform an action on an analytics insight (view, dismiss, act_upon).
    /// Workspace context is required (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// </remarks>
    public Task<UsageEnvelope> UpdateAnalyticsInsight(UpdateAnalyticsInsightRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analytics/insights"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            UpdateAnalyticsInsightError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Apply analytics insight action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="UpdateAnalyticsInsightError"/> instance.</returns>
    /// <remarks>
    /// Perform an action on an analytics insight (view, dismiss, act_upon).
    /// Workspace context is required (pass workspace_id via x-aidelly-workspace-id header or MCP workspace_id).
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, UpdateAnalyticsInsightError>> UpdateAnalyticsInsightAsResult(UpdateAnalyticsInsightRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/analytics/insights"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            UpdateAnalyticsInsightError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
