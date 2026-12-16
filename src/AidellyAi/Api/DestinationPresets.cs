using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Errors;
using AidellyAi.Models;
using AidellyAi.Requests.DestinationPresets;

namespace AidellyAi.Api;

/// <summary>
/// Multi-channel posting presets (#1351). Fan one post out to multiple
/// accounts/platforms with per-channel customization.
/// </summary>
public sealed class DestinationPresets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DestinationPresets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a destination preset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DestinationPresetsResponseCreateDestinationPreset"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDestinationPresetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a preset that applies per-channel transformations (caption templates,
    /// hashtag swaps, UTM parameters, media offsets) when a post is published to
    /// multiple accounts. Plan-gated by the workspace's subscription tier.
    /// </remarks>
    public Task<DestinationPresetsResponseCreateDestinationPreset> CreateDestinationPreset(CreateDestinationPresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/destination-presets"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DestinationPresetsResponseCreateDestinationPreset>(),
            CreateDestinationPresetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a destination preset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DestinationPresetsResponseCreateDestinationPreset"/> of <see cref="CreateDestinationPresetError"/> instance.</returns>
    /// <remarks>
    /// Creates a preset that applies per-channel transformations (caption templates,
    /// hashtag swaps, UTM parameters, media offsets) when a post is published to
    /// multiple accounts. Plan-gated by the workspace's subscription tier.
    /// </remarks>
    public Task<ApiResult<DestinationPresetsResponseCreateDestinationPreset, CreateDestinationPresetError>> CreateDestinationPresetAsResult(CreateDestinationPresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/destination-presets"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DestinationPresetsResponseCreateDestinationPreset>(),
            CreateDestinationPresetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List destination presets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DestinationPresetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDestinationPresetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists destination presets configured in the workspace. Presets define
    /// fan-out rules for publishing a single post to multiple accounts and
    /// platforms with per-channel transformations.
    /// </remarks>
    public Task<DestinationPresetsResponse> ListDestinationPresets(ListDestinationPresetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/destination-presets"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DestinationPresetsResponse>(),
            ListDestinationPresetsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List destination presets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DestinationPresetsResponse"/> of <see cref="ListDestinationPresetsError"/> instance.</returns>
    /// <remarks>
    /// Lists destination presets configured in the workspace. Presets define
    /// fan-out rules for publishing a single post to multiple accounts and
    /// platforms with per-channel transformations.
    /// </remarks>
    public Task<ApiResult<DestinationPresetsResponse, ListDestinationPresetsError>> ListDestinationPresetsAsResult(ListDestinationPresetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/destination-presets"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DestinationPresetsResponse>(),
            ListDestinationPresetsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Preview preset transformations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DestinationPresetsPreviewResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreviewDestinationPresetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Previews how a preset will transform a source post across its configured
    /// channels. Returns the derived per-channel posts without publishing them.
    /// </remarks>
    public Task<DestinationPresetsPreviewResponse> PreviewDestinationPreset(PreviewDestinationPresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/destination-presets/{id}/preview"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DestinationPresetsPreviewResponse>(),
            PreviewDestinationPresetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Preview preset transformations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DestinationPresetsPreviewResponse"/> of <see cref="PreviewDestinationPresetError"/> instance.</returns>
    /// <remarks>
    /// Previews how a preset will transform a source post across its configured
    /// channels. Returns the derived per-channel posts without publishing them.
    /// </remarks>
    public Task<ApiResult<DestinationPresetsPreviewResponse, PreviewDestinationPresetError>> PreviewDestinationPresetAsResult(PreviewDestinationPresetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/destination-presets/{id}/preview"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DestinationPresetsPreviewResponse>(),
            PreviewDestinationPresetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
