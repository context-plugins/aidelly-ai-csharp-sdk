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
using AidellyAi.Requests.Media;

namespace AidellyAi.Api;

public sealed class Media
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Media(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create signed media upload URL
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MediaUploadEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMediaUploadUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a media record and a signed Supabase Storage URL that the client uploads raw bytes to with an HTTP PUT. Works only for clients with direct network access to Supabase storage, such as Claude Code or a local CLI. Browser-sandboxed chat clients (ChatGPT, Claude.ai) block that network egress, so the hosted server hides this tool from them; aidelly_upload_media uploads server-side instead. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<MediaUploadEnvelope> CreateMediaUploadUrl(CreateMediaUploadUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/media/upload-url"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MediaUploadEnvelope>(),
            CreateMediaUploadUrlError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create signed media upload URL
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="MediaUploadEnvelope"/> of <see cref="CreateMediaUploadUrlError"/> instance.</returns>
    /// <remarks>
    /// Create a media record and a signed Supabase Storage URL that the client uploads raw bytes to with an HTTP PUT. Works only for clients with direct network access to Supabase storage, such as Claude Code or a local CLI. Browser-sandboxed chat clients (ChatGPT, Claude.ai) block that network egress, so the hosted server hides this tool from them; aidelly_upload_media uploads server-side instead. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<MediaUploadEnvelope, CreateMediaUploadUrlError>> CreateMediaUploadUrlAsResult(CreateMediaUploadUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/media/upload-url"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MediaUploadEnvelope>(),
            CreateMediaUploadUrlError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload media bytes in one step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MediaDirectUploadEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadMediaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stores media server-side for MCP clients that cannot PUT bytes to a signed
    /// upload URL (for example ChatGPT Apps). Provide exactly one of <c>file_base64</c>,
    /// <c>data_url</c>, or <c>source_url</c>. Returns <c>media_id</c> and <c>read_url</c> for post creation.
    /// </remarks>
    public Task<MediaDirectUploadEnvelope> UploadMedia(UploadMediaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/media/upload"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MediaDirectUploadEnvelope>(),
            UploadMediaError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload media bytes in one step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="MediaDirectUploadEnvelope"/> of <see cref="UploadMediaError"/> instance.</returns>
    /// <remarks>
    /// Stores media server-side for MCP clients that cannot PUT bytes to a signed
    /// upload URL (for example ChatGPT Apps). Provide exactly one of <c>file_base64</c>,
    /// <c>data_url</c>, or <c>source_url</c>. Returns <c>media_id</c> and <c>read_url</c> for post creation.
    /// </remarks>
    public Task<ApiResult<MediaDirectUploadEnvelope, UploadMediaError>> UploadMediaAsResult(UploadMediaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/media/upload"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MediaDirectUploadEnvelope>(),
            UploadMediaError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
