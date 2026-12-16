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
using AidellyAi.Requests.Photos;

namespace AidellyAi.Api;

public sealed class Photos
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Photos(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Upload a photo to a platform's media gallery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePhotoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePhotoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Upload a single photo to a connected social platform's gallery,
    /// separate from publishing a post. Distinct from <c>/posts</c> because
    /// photos and posts have different lifecycle semantics — a photo
    /// lives in the platform's gallery and persists independently of
    /// any post.
    /// <para>
    /// <b>Supported platforms:</b>
    /// - <c>google_business</c> — uploads to a Google Business Profile location
    /// gallery. <c>account_id</c> is the location resource name (e.g.
    /// <c>accounts/12345/locations/67890</c> or the relative <c>locations/67890</c>),
    /// and <c>category</c> controls where the photo lands on the listing.
    /// </para>
    /// <para>
    /// Photos uploaded as <c>PROFILE</c> / <c>LOGO</c> / <c>COVER</c> replace the
    /// location's identity photos. Other categories (EXTERIOR, INTERIOR,
    /// PRODUCT, MENU, etc.) append to the gallery.
    /// </para>
    /// </remarks>
    public Task<CreatePhotoResponse> CreatePhoto(CreatePhotoOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/photos"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePhotoResponse>(),
            CreatePhotoError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload a photo to a platform's media gallery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePhotoResponse"/> of <see cref="CreatePhotoError"/> instance.</returns>
    /// <remarks>
    /// Upload a single photo to a connected social platform's gallery,
    /// separate from publishing a post. Distinct from <c>/posts</c> because
    /// photos and posts have different lifecycle semantics — a photo
    /// lives in the platform's gallery and persists independently of
    /// any post.
    /// <para>
    /// <b>Supported platforms:</b>
    /// - <c>google_business</c> — uploads to a Google Business Profile location
    /// gallery. <c>account_id</c> is the location resource name (e.g.
    /// <c>accounts/12345/locations/67890</c> or the relative <c>locations/67890</c>),
    /// and <c>category</c> controls where the photo lands on the listing.
    /// </para>
    /// <para>
    /// Photos uploaded as <c>PROFILE</c> / <c>LOGO</c> / <c>COVER</c> replace the
    /// location's identity photos. Other categories (EXTERIOR, INTERIOR,
    /// PRODUCT, MENU, etc.) append to the gallery.
    /// </para>
    /// </remarks>
    public Task<ApiResult<CreatePhotoResponse, CreatePhotoError>> CreatePhotoAsResult(CreatePhotoOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/photos"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", request.IdempotencyKey)],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePhotoResponse>(),
            CreatePhotoError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
