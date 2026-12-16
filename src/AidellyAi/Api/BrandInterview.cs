using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.ErrorResponse;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Models;
using AidellyAi.Requests.BrandInterview;

namespace AidellyAi.Api;

/// <summary>
/// Brand Interview question track generator (#812). Public API preview.
/// </summary>
public sealed class BrandInterview
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal BrandInterview(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Generate a Brand Interview question track
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IdeasInterviewQuestionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Returns a brand-aware list of interview
    /// questions for the current workspace. Default count is 8. The
    /// client walks the user through them one at a time and POSTs each
    /// answer to /ideas as a new idea with <c>origin = brand_interview</c>.
    /// </remarks>
    public Task<IdeasInterviewQuestionsResponse> GenerateBrandInterviewQuestions(GenerateBrandInterviewQuestionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ideas/interview/questions"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IdeasInterviewQuestionsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate a Brand Interview question track
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IdeasInterviewQuestionsResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Returns a brand-aware list of interview
    /// questions for the current workspace. Default count is 8. The
    /// client walks the user through them one at a time and POSTs each
    /// answer to /ideas as a new idea with <c>origin = brand_interview</c>.
    /// </remarks>
    public Task<ApiResult<IdeasInterviewQuestionsResponse, RawError>> GenerateBrandInterviewQuestionsAsResult(GenerateBrandInterviewQuestionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ideas/interview/questions"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IdeasInterviewQuestionsResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
