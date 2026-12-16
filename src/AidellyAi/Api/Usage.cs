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
using AidellyAi.Requests.Usage;

namespace AidellyAi.Api;

public sealed class Usage
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Usage(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get AI credit balance snapshot
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AiCreditBalanceEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCreditBalanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the workspace's current AI credit balance and allocation details.
    /// Includes plan credits, trial credits, purchased credits, and usage metrics.
    /// No query parameters required; scoped to the authenticated user's workspace
    /// (via X-Aidelly-Workspace-Id header or workspace-scoped API key).
    /// </remarks>
    public Task<AiCreditBalanceEnvelope> GetAiCreditBalance(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ai-credits"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AiCreditBalanceEnvelope>(),
            GetAiCreditBalanceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AI credit balance snapshot
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AiCreditBalanceEnvelope"/> of <see cref="GetAiCreditBalanceError"/> instance.</returns>
    /// <remarks>
    /// Returns the workspace's current AI credit balance and allocation details.
    /// Includes plan credits, trial credits, purchased credits, and usage metrics.
    /// No query parameters required; scoped to the authenticated user's workspace
    /// (via X-Aidelly-Workspace-Id header or workspace-scoped API key).
    /// </remarks>
    public Task<ApiResult<AiCreditBalanceEnvelope, GetAiCreditBalanceError>> GetAiCreditBalanceAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ai-credits"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AiCreditBalanceEnvelope>(),
            GetAiCreditBalanceError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Usage summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUsageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get usage metrics and current plan-aware limits for the API key.
    /// </remarks>
    public Task<UsageEnvelope> GetUsage(GetUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/usage"),
            [],
            [new Param("from", request.From?.ToIso8601()), new Param("to", request.To?.ToIso8601())],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetUsageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Usage summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="GetUsageError"/> instance.</returns>
    /// <remarks>
    /// Get usage metrics and current plan-aware limits for the API key.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, GetUsageError>> GetUsageAsResult(GetUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/usage"),
            [],
            [new Param("from", request.From?.ToIso8601()), new Param("to", request.To?.ToIso8601())],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            GetUsageError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
