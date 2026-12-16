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
using AidellyAi.Requests.Repurpose;

namespace AidellyAi.Api;

public sealed class Repurpose
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Repurpose(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a repurpose job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RepurposeJobEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRepurposeJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Synchronously extracts the source content, distills it, generates one
    /// (medium, shape) output, persists the job, and charges AI credits.
    /// Returns the completed job.
    /// </remarks>
    public Task<RepurposeJobEnvelope> CreateRepurposeJob(CreateRepurposeJobOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/repurpose/jobs"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RepurposeJobEnvelope>(),
            CreateRepurposeJobError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a repurpose job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RepurposeJobEnvelope"/> of <see cref="CreateRepurposeJobError"/> instance.</returns>
    /// <remarks>
    /// Synchronously extracts the source content, distills it, generates one
    /// (medium, shape) output, persists the job, and charges AI credits.
    /// Returns the completed job.
    /// </remarks>
    public Task<ApiResult<RepurposeJobEnvelope, CreateRepurposeJobError>> CreateRepurposeJobAsResult(CreateRepurposeJobOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/repurpose/jobs"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RepurposeJobEnvelope>(),
            CreateRepurposeJobError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a repurpose job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RepurposeJobEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRepurposeJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a single repurpose job by id.
    /// </remarks>
    public Task<RepurposeJobEnvelope> GetRepurposeJob(GetRepurposeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/repurpose/jobs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RepurposeJobEnvelope>(),
            GetRepurposeJobError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a repurpose job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RepurposeJobEnvelope"/> of <see cref="GetRepurposeJobError"/> instance.</returns>
    /// <remarks>
    /// Get a single repurpose job by id.
    /// </remarks>
    public Task<ApiResult<RepurposeJobEnvelope, GetRepurposeJobError>> GetRepurposeJobAsResult(GetRepurposeJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/repurpose/jobs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RepurposeJobEnvelope>(),
            GetRepurposeJobError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List repurpose jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RepurposeJobListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRepurposeJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the most recent repurpose jobs for the authenticated workspace.
    /// </remarks>
    public Task<RepurposeJobListEnvelope> ListRepurposeJobs(ListRepurposeJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/repurpose/jobs"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RepurposeJobListEnvelope>(),
            ListRepurposeJobsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List repurpose jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RepurposeJobListEnvelope"/> of <see cref="ListRepurposeJobsError"/> instance.</returns>
    /// <remarks>
    /// Returns the most recent repurpose jobs for the authenticated workspace.
    /// </remarks>
    public Task<ApiResult<RepurposeJobListEnvelope, ListRepurposeJobsError>> ListRepurposeJobsAsResult(ListRepurposeJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/repurpose/jobs"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RepurposeJobListEnvelope>(),
            ListRepurposeJobsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
