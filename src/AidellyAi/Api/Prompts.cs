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
using AidellyAi.Requests.Prompts;

namespace AidellyAi.Api;

/// <summary>
/// Prompt library execution for AI-generated content (#2005).
/// Run prompts with custom inputs and receive generated output.
/// Listing requires <c>prompts:read</c>; running requires <c>prompts:write</c>.
/// </summary>
public sealed class Prompts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Prompts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List workspace prompts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPromptsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List reusable prompt templates available in the selected workspace. Returns templates to inspect and select before execution; use limit (1-50) and cursor for pagination. Does not run prompts.
    /// </remarks>
    public Task<UsageEnvelope> ListPrompts(ListPromptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListPromptsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace prompts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="ListPromptsError"/> instance.</returns>
    /// <remarks>
    /// List reusable prompt templates available in the selected workspace. Returns templates to inspect and select before execution; use limit (1-50) and cursor for pagination. Does not run prompts.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, ListPromptsError>> ListPromptsAsResult(ListPromptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prompts"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UsageEnvelope>(),
            ListPromptsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute a prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UsageEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RunPromptError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Run a saved prompt template by id with its template variables in input_values. Generates an AI result, spends the applicable AI credits, and saves the prompt run. Template ids come from aidelly_list_prompts. Returns the generated result. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<UsageEnvelope> RunPrompt(RunPromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/prompts/{id}/run"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            RunPromptError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Execute a prompt
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UsageEnvelope"/> of <see cref="RunPromptError"/> instance.</returns>
    /// <remarks>
    /// Run a saved prompt template by id with its template variables in input_values. Generates an AI result, spends the applicable AI credits, and saves the prompt run. Template ids come from aidelly_list_prompts. Returns the generated result. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<UsageEnvelope, RunPromptError>> RunPromptAsResult(RunPromptRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/prompts/{id}/run"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UsageEnvelope>(),
            RunPromptError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
