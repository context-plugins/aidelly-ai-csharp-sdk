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
using AidellyAi.Requests.WhiteLabel;

namespace AidellyAi.Api;

/// <summary>
/// Agency white-label branding configuration (#1644). Manage logos, colors, emails,
/// and visibility toggles for white-label agency tenants.
/// </summary>
public sealed class WhiteLabel
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WhiteLabel(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get white-label configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WhiteLabelConfigEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWhiteLabelConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the current white-label branding configuration for an agency,
    /// including logo URLs, colors, domain verification status, and DNS instructions.
    /// <para>
    /// Domain verification status and DNS instructions are read-only here; to change
    /// the domain, use the in-app domain verification flow which handles DNS challenges.
    /// </para>
    /// </remarks>
    public Task<WhiteLabelConfigEnvelope> GetWhiteLabelConfig(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/white-label"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WhiteLabelConfigEnvelope>(),
            GetWhiteLabelConfigError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get white-label configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WhiteLabelConfigEnvelope"/> of <see cref="GetWhiteLabelConfigError"/> instance.</returns>
    /// <remarks>
    /// Returns the current white-label branding configuration for an agency,
    /// including logo URLs, colors, domain verification status, and DNS instructions.
    /// <para>
    /// Domain verification status and DNS instructions are read-only here; to change
    /// the domain, use the in-app domain verification flow which handles DNS challenges.
    /// </para>
    /// </remarks>
    public Task<ApiResult<WhiteLabelConfigEnvelope, GetWhiteLabelConfigError>> GetWhiteLabelConfigAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/white-label"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WhiteLabelConfigEnvelope>(),
            GetWhiteLabelConfigError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update white-label configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WhiteLabelConfigEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWhiteLabelConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update the agency's white-label branding, email settings, and visibility toggles. Returns the updated configuration with the current domain status. Custom domains are changed and verified in the Aidelly app, which validates domain ownership. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<WhiteLabelConfigEnvelope> UpdateWhiteLabelConfig(UpdateWhiteLabelConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/white-label"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WhiteLabelConfigEnvelope>(),
            UpdateWhiteLabelConfigError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update white-label configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="WhiteLabelConfigEnvelope"/> of <see cref="UpdateWhiteLabelConfigError"/> instance.</returns>
    /// <remarks>
    /// Update the agency's white-label branding, email settings, and visibility toggles. Returns the updated configuration with the current domain status. Custom domains are changed and verified in the Aidelly app, which validates domain ownership. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<WhiteLabelConfigEnvelope, UpdateWhiteLabelConfigError>> UpdateWhiteLabelConfigAsResult(UpdateWhiteLabelConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/white-label"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WhiteLabelConfigEnvelope>(),
            UpdateWhiteLabelConfigError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
