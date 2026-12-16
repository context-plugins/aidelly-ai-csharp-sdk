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
using AidellyAi.Requests.Accounts;

namespace AidellyAi.Api;

public sealed class Accounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Accounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List postable accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountsEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAccountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a flat list of every postable account the authenticated user has connected,
    /// including sub-accounts such as Facebook Pages, Instagram Business accounts, and
    /// LinkedIn company pages.
    /// <para>
    /// Use the <c>id</c> field from each account as the <c>account_id</c> when creating a post to
    /// target that specific account. If <c>account_id</c> is omitted from a post request, the
    /// default account for that platform is used.
    /// </para>
    /// <para>
    /// <b>Account types returned per platform:</b>
    /// - <b>facebook</b> — one entry per Facebook Page (<c>account_type: page</c>)
    /// - <b>instagram</b> — one entry per Instagram Business account (<c>account_type: business</c>)
    /// - <b>linkedin</b> — one entry for the personal profile (<c>account_type: personal</c>) + one per company page (<c>account_type: company</c>)
    /// - <b>google_business</b> — one entry per Google Business Profile location (<c>account_type: location</c>); the <c>id</c> is the full <c>accounts/{accountId}/locations/{locationId}</c> resource name
    /// - <b>bluesky / threads / pinterest / tiktok / twitter / youtube / mastodon</b> — one entry per connection (<c>account_type: personal</c>). For <c>mastodon</c>, <c>instance_url</c> identifies the federated instance the account lives on.
    /// </para>
    /// </remarks>
    public Task<AccountsEnvelope> ListAccounts(ListAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts"),
            [],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountsEnvelope>(),
            ListAccountsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List postable accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountsEnvelope"/> of <see cref="ListAccountsError"/> instance.</returns>
    /// <remarks>
    /// Returns a flat list of every postable account the authenticated user has connected,
    /// including sub-accounts such as Facebook Pages, Instagram Business accounts, and
    /// LinkedIn company pages.
    /// <para>
    /// Use the <c>id</c> field from each account as the <c>account_id</c> when creating a post to
    /// target that specific account. If <c>account_id</c> is omitted from a post request, the
    /// default account for that platform is used.
    /// </para>
    /// <para>
    /// <b>Account types returned per platform:</b>
    /// - <b>facebook</b> — one entry per Facebook Page (<c>account_type: page</c>)
    /// - <b>instagram</b> — one entry per Instagram Business account (<c>account_type: business</c>)
    /// - <b>linkedin</b> — one entry for the personal profile (<c>account_type: personal</c>) + one per company page (<c>account_type: company</c>)
    /// - <b>google_business</b> — one entry per Google Business Profile location (<c>account_type: location</c>); the <c>id</c> is the full <c>accounts/{accountId}/locations/{locationId}</c> resource name
    /// - <b>bluesky / threads / pinterest / tiktok / twitter / youtube / mastodon</b> — one entry per connection (<c>account_type: personal</c>). For <c>mastodon</c>, <c>instance_url</c> identifies the federated instance the account lives on.
    /// </para>
    /// </remarks>
    public Task<ApiResult<AccountsEnvelope, ListAccountsError>> ListAccountsAsResult(ListAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts"),
            [],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountsEnvelope>(),
            ListAccountsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List social-connect attempts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConnectionAttemptsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConnectionAttemptsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns recent social-connect (OAuth) attempts recorded for the workspace,
    /// newest first — including the ones that FAILED. Use it to see why a client's
    /// "Connect account" flow did not produce a connection.
    /// <para>
    /// Each attempt records the platform, who initiated it, whether it succeeded,
    /// and the provider or Aidelly error code when it did not.
    /// </para>
    /// <para>
    /// <b>Visibility:</b> a key belonging to the workspace's billing owner sees every
    /// attempt in the workspace. Any other member's key sees only the attempts
    /// that member initiated.
    /// </para>
    /// <para>
    /// Attempts are best-effort telemetry: they are recorded outside the connect
    /// flow and are never used to decide whether a connection exists. Query
    /// <c>/accounts</c> for the authoritative list of connected accounts.
    /// </para>
    /// </remarks>
    public Task<ConnectionAttemptsResponse> ListConnectionAttempts(ListConnectionAttemptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/connection-attempts"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("outcome", request.Outcome),
                new Param("cursor", request.Cursor),
            ],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConnectionAttemptsResponse>(),
            ListConnectionAttemptsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List social-connect attempts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ConnectionAttemptsResponse"/> of <see cref="ListConnectionAttemptsError"/> instance.</returns>
    /// <remarks>
    /// Returns recent social-connect (OAuth) attempts recorded for the workspace,
    /// newest first — including the ones that FAILED. Use it to see why a client's
    /// "Connect account" flow did not produce a connection.
    /// <para>
    /// Each attempt records the platform, who initiated it, whether it succeeded,
    /// and the provider or Aidelly error code when it did not.
    /// </para>
    /// <para>
    /// <b>Visibility:</b> a key belonging to the workspace's billing owner sees every
    /// attempt in the workspace. Any other member's key sees only the attempts
    /// that member initiated.
    /// </para>
    /// <para>
    /// Attempts are best-effort telemetry: they are recorded outside the connect
    /// flow and are never used to decide whether a connection exists. Query
    /// <c>/accounts</c> for the authoritative list of connected accounts.
    /// </para>
    /// </remarks>
    public Task<ApiResult<ConnectionAttemptsResponse, ListConnectionAttemptsError>> ListConnectionAttemptsAsResult(ListConnectionAttemptsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/connection-attempts"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("outcome", request.Outcome),
                new Param("cursor", request.Cursor),
            ],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ConnectionAttemptsResponse>(),
            ListConnectionAttemptsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Pinterest boards
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccountsPinterestBoardsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPinterestBoardsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns sanitized boards from the active Pinterest connection. Use a returned
    /// board <c>id</c> as <c>content.platform_specific.board_id</c> when creating a Pinterest post.
    /// When <c>board_id</c> is omitted on create, Aidelly may also use a board saved on the
    /// connected account or workspace/user posting defaults (see Pinterest <c>platform_specific</c>).
    /// </remarks>
    public Task<AccountsPinterestBoardsResponse> ListPinterestBoards(ListPinterestBoardsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/accounts/pinterest/boards"),
            [],
            [new Param("page_size", request.PageSize), new Param("bookmark", request.Bookmark)],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountsPinterestBoardsResponse>(),
            ListPinterestBoardsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Pinterest boards
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AccountsPinterestBoardsResponse"/> of <see cref="ListPinterestBoardsError"/> instance.</returns>
    /// <remarks>
    /// Returns sanitized boards from the active Pinterest connection. Use a returned
    /// board <c>id</c> as <c>content.platform_specific.board_id</c> when creating a Pinterest post.
    /// When <c>board_id</c> is omitted on create, Aidelly may also use a board saved on the
    /// connected account or workspace/user posting defaults (see Pinterest <c>platform_specific</c>).
    /// </remarks>
    public Task<ApiResult<AccountsPinterestBoardsResponse, ListPinterestBoardsError>> ListPinterestBoardsAsResult(ListPinterestBoardsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/accounts/pinterest/boards"),
            [],
            [new Param("page_size", request.PageSize), new Param("bookmark", request.Bookmark)],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccountsPinterestBoardsResponse>(),
            ListPinterestBoardsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
