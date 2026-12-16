using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.ErrorResponse;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Errors;
using AidellyAi.Models;
using AidellyAi.Requests.Ecommerce;

namespace AidellyAi.Api;

/// <summary>
/// E-commerce store connections (Shopify, WooCommerce, Etsy, Wix) and
/// product browsing. Public API preview — route handlers ship in a
/// follow-up release; in-app behavior already lives at /api/ecommerce/*.
/// </summary>
public sealed class Ecommerce
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ecommerce(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Connect a new e-commerce store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EcommerceStoresResponseWithDataAsEcommerceStore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConnectEcommerceStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Verifies credentials against the provider,
    /// persists the connection, and kicks off the initial product sync.
    /// Credentials are discriminated on <c>provider</c> — current Shopify apps
    /// use a Client ID + Client secret, legacy Shopify apps may use an access
    /// token, WooCommerce needs consumer key+secret, and Etsy/Wix use OAuth
    /// tokens.
    /// </remarks>
    public Task<EcommerceStoresResponseWithDataAsEcommerceStore> ConnectEcommerceStore(ConnectEcommerceStoreOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ecommerce/stores"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EcommerceStoresResponseWithDataAsEcommerceStore>(),
            ConnectEcommerceStoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Connect a new e-commerce store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EcommerceStoresResponseWithDataAsEcommerceStore"/> of <see cref="ConnectEcommerceStoreError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Verifies credentials against the provider,
    /// persists the connection, and kicks off the initial product sync.
    /// Credentials are discriminated on <c>provider</c> — current Shopify apps
    /// use a Client ID + Client secret, legacy Shopify apps may use an access
    /// token, WooCommerce needs consumer key+secret, and Etsy/Wix use OAuth
    /// tokens.
    /// </remarks>
    public Task<ApiResult<EcommerceStoresResponseWithDataAsEcommerceStore, ConnectEcommerceStoreError>> ConnectEcommerceStoreAsResult(ConnectEcommerceStoreOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ecommerce/stores"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EcommerceStoresResponseWithDataAsEcommerceStore>(),
            ConnectEcommerceStoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disconnect an e-commerce store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EcommerceStoresResponseDisconnectEcommerceStore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisconnectEcommerceStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Revokes the stored credential and stops future
    /// syncs. Already-imported products stay available so previously
    /// scheduled posts don't break.
    /// </remarks>
    public Task<EcommerceStoresResponseDisconnectEcommerceStore> DisconnectEcommerceStore(DisconnectEcommerceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ecommerce/stores/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresResponseDisconnectEcommerceStore>(),
            DisconnectEcommerceStoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disconnect an e-commerce store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EcommerceStoresResponseDisconnectEcommerceStore"/> of <see cref="DisconnectEcommerceStoreError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Revokes the stored credential and stops future
    /// syncs. Already-imported products stay available so previously
    /// scheduled posts don't break.
    /// </remarks>
    public Task<ApiResult<EcommerceStoresResponseDisconnectEcommerceStore, DisconnectEcommerceStoreError>> DisconnectEcommerceStoreAsResult(DisconnectEcommerceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ecommerce/stores/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresResponseDisconnectEcommerceStore>(),
            DisconnectEcommerceStoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get one connected e-commerce store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EcommerceStoresResponseWithDataAsEcommerceStore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEcommerceStoreError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read one connected e-commerce store by id. Read-only.
    /// </remarks>
    public Task<EcommerceStoresResponseWithDataAsEcommerceStore> GetEcommerceStore(GetEcommerceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ecommerce/stores/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresResponseWithDataAsEcommerceStore>(),
            GetEcommerceStoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get one connected e-commerce store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EcommerceStoresResponseWithDataAsEcommerceStore"/> of <see cref="GetEcommerceStoreError"/> instance.</returns>
    /// <remarks>
    /// Read one connected e-commerce store by id. Read-only.
    /// </remarks>
    public Task<ApiResult<EcommerceStoresResponseWithDataAsEcommerceStore, GetEcommerceStoreError>> GetEcommerceStoreAsResult(GetEcommerceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ecommerce/stores/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresResponseWithDataAsEcommerceStore>(),
            GetEcommerceStoreError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List products across connected stores
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EcommerceProductsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Returns active products from the workspace's
    /// connected stores. Filter by store id, search by title or SKU.
    /// </remarks>
    public Task<EcommerceProductsResponse> ListEcommerceProducts(ListEcommerceProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ecommerce/products"),
            [],
            [
                new Param("store_id", request.StoreId),
                new Param("q", request.Q),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceProductsResponse>(),
            RawErrorResponse.Instance,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List products across connected stores
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EcommerceProductsResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Returns active products from the workspace's
    /// connected stores. Filter by store id, search by title or SKU.
    /// </remarks>
    public Task<ApiResult<EcommerceProductsResponse, RawError>> ListEcommerceProductsAsResult(ListEcommerceProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ecommerce/products"),
            [],
            [
                new Param("store_id", request.StoreId),
                new Param("q", request.Q),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceProductsResponse>(),
            RawErrorResponse.Instance,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List connected e-commerce stores for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EcommerceStoresResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEcommerceStoresError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Returns Shopify, WooCommerce, Etsy, and Wix
    /// connections scoped to the current workspace. Route handler ships in
    /// a follow-up release; today this is available at /api/ecommerce/stores.
    /// </remarks>
    public Task<EcommerceStoresResponse> ListEcommerceStores(ListEcommerceStoresRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ecommerce/stores"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresResponse>(),
            ListEcommerceStoresError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List connected e-commerce stores for the workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EcommerceStoresResponse"/> of <see cref="ListEcommerceStoresError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Returns Shopify, WooCommerce, Etsy, and Wix
    /// connections scoped to the current workspace. Route handler ships in
    /// a follow-up release; today this is available at /api/ecommerce/stores.
    /// </remarks>
    public Task<ApiResult<EcommerceStoresResponse, ListEcommerceStoresError>> ListEcommerceStoresAsResult(ListEcommerceStoresRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ecommerce/stores"),
            [],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresResponse>(),
            ListEcommerceStoresError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Re-sync products for a connected store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EcommerceStoresSyncResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Public API preview. Incremental sync — Aidelly only fetches what
    /// changed since the last sync. Large catalogs stream in the
    /// background without blocking the response.
    /// </remarks>
    public Task<EcommerceStoresSyncResponse> SyncEcommerceStore(SyncEcommerceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ecommerce/stores/{id}/sync"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresSyncResponse>(),
            RawErrorResponse.Instance,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Re-sync products for a connected store
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EcommerceStoresSyncResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Public API preview. Incremental sync — Aidelly only fetches what
    /// changed since the last sync. Large catalogs stream in the
    /// background without blocking the response.
    /// </remarks>
    public Task<ApiResult<EcommerceStoresSyncResponse, RawError>> SyncEcommerceStoreAsResult(SyncEcommerceStoreRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ecommerce/stores/{id}/sync"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<EcommerceStoresSyncResponse>(),
            RawErrorResponse.Instance,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
