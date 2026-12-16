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
using AidellyAi.Requests.Ideas;

namespace AidellyAi.Api;

public sealed class Ideas
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ideas(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new idea on the workspace's idea board
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IdeaEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIdeaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a blank idea, or seeds one from a writing prompt or trending
    /// topic. When <c>initial_body</c> (or <c>seed_topic</c>) is provided, that text is
    /// stored as the idea's first timeline entry so the editor opens with
    /// something to build on.
    /// </remarks>
    public Task<IdeaEnvelope> CreateIdea(CreateIdeaOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ideas"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IdeaEnvelope>(),
            CreateIdeaError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new idea on the workspace's idea board
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IdeaEnvelope"/> of <see cref="CreateIdeaError"/> instance.</returns>
    /// <remarks>
    /// Creates a blank idea, or seeds one from a writing prompt or trending
    /// topic. When <c>initial_body</c> (or <c>seed_topic</c>) is provided, that text is
    /// stored as the idea's first timeline entry so the editor opens with
    /// something to build on.
    /// </remarks>
    public Task<ApiResult<IdeaEnvelope, CreateIdeaError>> CreateIdeaAsResult(CreateIdeaOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ideas"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IdeaEnvelope>(),
            CreateIdeaError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List ideas on the workspace's idea board
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IdeaListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdeasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the workspace's idea cards, freshest first (pinned cards first).
    /// Each card includes the most recent entry preview, entry count, audio
    /// flag, and polish count. Requires a workspace-scoped API key or the
    /// <c>X-Aidelly-Workspace-Id</c> header.
    /// </remarks>
    public Task<IdeaListEnvelope> ListIdeas(ListIdeasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ideas"),
            [],
            [new Param("include_archived", request.IncludeArchived)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IdeaListEnvelope>(),
            ListIdeasError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List ideas on the workspace's idea board
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IdeaListEnvelope"/> of <see cref="ListIdeasError"/> instance.</returns>
    /// <remarks>
    /// Returns the workspace's idea cards, freshest first (pinned cards first).
    /// Each card includes the most recent entry preview, entry count, audio
    /// flag, and polish count. Requires a workspace-scoped API key or the
    /// <c>X-Aidelly-Workspace-Id</c> header.
    /// </remarks>
    public Task<ApiResult<IdeaListEnvelope, ListIdeasError>> ListIdeasAsResult(ListIdeasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ideas"),
            [],
            [new Param("include_archived", request.IncludeArchived)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IdeaListEnvelope>(),
            ListIdeasError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
