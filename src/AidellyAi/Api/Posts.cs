using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Errors;
using AidellyAi.Models;
using AidellyAi.Requests.Posts;

namespace AidellyAi.Api;

/// <summary>
/// Post creation, scheduling, and management. Includes comments (discussions)
/// for threaded collaboration on post drafts. Requires <c>posts:read</c> or <c>posts:write</c>;
/// comments additionally require <c>comments:read</c> or <c>comments:write</c> scopes.
/// </summary>
public sealed class Posts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Posts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create many posts in one call
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BulkPostsEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BulkCreatePostsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates up to 50 posts in a single request. Each item takes the same shape
    /// as <c>POST /posts</c>.
    /// <para>
    /// Returns <c>201</c> when every item was accepted and <c>207</c> when some failed. In
    /// both cases the body carries a <c>results</c> array with one entry per input
    /// post, in request order, each with an <c>index</c> and either the created post
    /// or an error — inspect it rather than assuming the whole batch succeeded.
    /// </para>
    /// <para>
    /// As with <c>POST /posts</c>, acceptance is not delivery: poll <c>GET /posts/{id}</c>
    /// for each created post.
    /// </para>
    /// <para>
    /// Limits: the rate limit is charged <b>per post, not per request</b>, so a
    /// 20-post batch costs 20 write units. This endpoint saves round trips, not
    /// quota. If the batch would exceed your daily scheduling limit it is
    /// rejected with <c>429</c> before any post is created, so no partial run is left
    /// behind.
    /// </para>
    /// </remarks>
    public Task<BulkPostsEnvelope> BulkCreatePosts(BulkCreatePostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/bulk"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BulkPostsEnvelope>(),
            BulkCreatePostsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create many posts in one call
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BulkPostsEnvelope"/> of <see cref="BulkCreatePostsError"/> instance.</returns>
    /// <remarks>
    /// Creates up to 50 posts in a single request. Each item takes the same shape
    /// as <c>POST /posts</c>.
    /// <para>
    /// Returns <c>201</c> when every item was accepted and <c>207</c> when some failed. In
    /// both cases the body carries a <c>results</c> array with one entry per input
    /// post, in request order, each with an <c>index</c> and either the created post
    /// or an error — inspect it rather than assuming the whole batch succeeded.
    /// </para>
    /// <para>
    /// As with <c>POST /posts</c>, acceptance is not delivery: poll <c>GET /posts/{id}</c>
    /// for each created post.
    /// </para>
    /// <para>
    /// Limits: the rate limit is charged <b>per post, not per request</b>, so a
    /// 20-post batch costs 20 write units. This endpoint saves round trips, not
    /// quota. If the batch would exceed your daily scheduling limit it is
    /// rejected with <c>429</c> before any post is created, so no partial run is left
    /// behind.
    /// </para>
    /// </remarks>
    public Task<ApiResult<BulkPostsEnvelope, BulkCreatePostsError>> BulkCreatePostsAsResult(BulkCreatePostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/bulk"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BulkPostsEnvelope>(),
            BulkCreatePostsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel a scheduled post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancel one post so it does not publish: its status becomes canceled and the record is kept. Posts that are already completed, failed, or canceled are rejected with 409. Pending auto-recycle entries for the post are left as they are; aidelly_cancel_scheduled_post also cancels those. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<PostEnvelope> CancelPost(CancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}/cancel"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<PostEnvelope>(),
            CancelPostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel a scheduled post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostEnvelope"/> of <see cref="CancelPostError"/> instance.</returns>
    /// <remarks>
    /// Cancel one post so it does not publish: its status becomes canceled and the record is kept. Posts that are already completed, failed, or canceled are rejected with 409. Pending auto-recycle entries for the post are left as they are; aidelly_cancel_scheduled_post also cancels those. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<PostEnvelope, CancelPostError>> CancelPostAsResult(CancelPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}/cancel"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<PostEnvelope>(),
            CancelPostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create post (immediate or scheduled)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accepts a post for asynchronous immediate publishing or future scheduling.
    /// A <c>201</c> response confirms queue acceptance, not delivery to the provider.
    /// Poll <c>GET /posts/{id}</c> and only treat <c>status: completed</c> with a non-null
    /// <c>provider_post_id</c> as confirmed publication. When the workspace
    /// has Team Approvals enabled (<c>require_member_approval</c> or designated approvers),
    /// gated callers receive <c>mode: pending_approval</c> and the post is held with
    /// <c>approval_status: pending</c> until an approver signs off via <c>POST /posts/approvals</c>.
    /// </remarks>
    public Task<PostEnvelope> CreatePost(CreatePostOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostEnvelope>(),
            CreatePostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create post (immediate or scheduled)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostEnvelope"/> of <see cref="CreatePostError"/> instance.</returns>
    /// <remarks>
    /// Accepts a post for asynchronous immediate publishing or future scheduling.
    /// A <c>201</c> response confirms queue acceptance, not delivery to the provider.
    /// Poll <c>GET /posts/{id}</c> and only treat <c>status: completed</c> with a non-null
    /// <c>provider_post_id</c> as confirmed publication. When the workspace
    /// has Team Approvals enabled (<c>require_member_approval</c> or designated approvers),
    /// gated callers receive <c>mode: pending_approval</c> and the post is held with
    /// <c>approval_status: pending</c> until an approver signs off via <c>POST /posts/approvals</c>.
    /// </remarks>
    public Task<ApiResult<PostEnvelope, CreatePostError>> CreatePostAsResult(CreatePostOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostEnvelope>(),
            CreatePostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a comment on a post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CommentEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePostCommentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a comment on a post. Text body is required; @mention parsing is automatic. Replies require parent_comment_id pointing to the root comment.
    /// </remarks>
    public Task<CommentEnvelope> CreatePostComment(CreatePostCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}/comments"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CommentEnvelope>(),
            CreatePostCommentError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a comment on a post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CommentEnvelope"/> of <see cref="CreatePostCommentError"/> instance.</returns>
    /// <remarks>
    /// Create a comment on a post. Text body is required; @mention parsing is automatic. Replies require parent_comment_id pointing to the root comment.
    /// </remarks>
    public Task<ApiResult<CommentEnvelope, CreatePostCommentError>> CreatePostCommentAsResult(CreatePostCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}/comments"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CommentEnvelope>(),
            CreatePostCommentError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a comment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostsCommentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePostCommentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Soft delete a comment. Only the author or workspace owner can delete comments.
    /// </remarks>
    public Task<PostsCommentsResponse> DeletePostComment(DeletePostCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}/comments/{commentId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("commentId", request.CommentId)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<PostsCommentsResponse>(),
            DeletePostCommentError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a comment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostsCommentsResponse"/> of <see cref="DeletePostCommentError"/> instance.</returns>
    /// <remarks>
    /// Soft delete a comment. Only the author or workspace owner can delete comments.
    /// </remarks>
    public Task<ApiResult<PostsCommentsResponse, DeletePostCommentError>> DeletePostCommentAsResult(DeletePostCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}/comments/{commentId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("commentId", request.CommentId)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<PostsCommentsResponse>(),
            DeletePostCommentError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get post by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get one post by its UUID. Delivery is confirmed only when status is completed and provider_post_id is non-null. A failed status includes error_code and error.
    /// </remarks>
    public Task<PostEnvelope> GetPost(GetPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostEnvelope>(),
            GetPostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get post by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostEnvelope"/> of <see cref="GetPostError"/> instance.</returns>
    /// <remarks>
    /// Get one post by its UUID. Delivery is confirmed only when status is completed and provider_post_id is non-null. A failed status includes error_code and error.
    /// </remarks>
    public Task<ApiResult<PostEnvelope, GetPostError>> GetPostAsResult(GetPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostEnvelope>(),
            GetPostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get post analytics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostsAnalyticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPostAnalyticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves analytics metrics for a post including views, impressions,
    /// likes, comments, shares, and saves from the platform. Metrics are
    /// available only for published posts with a provider_post_id.
    /// </remarks>
    public Task<PostsAnalyticsResponse> GetPostAnalytics(GetPostAnalyticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}/analytics"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("granularity", request.Granularity),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
            ],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostsAnalyticsResponse>(),
            GetPostAnalyticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get post analytics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostsAnalyticsResponse"/> of <see cref="GetPostAnalyticsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves analytics metrics for a post including views, impressions,
    /// likes, comments, shares, and saves from the platform. Metrics are
    /// available only for published posts with a provider_post_id.
    /// </remarks>
    public Task<ApiResult<PostsAnalyticsResponse, GetPostAnalyticsError>> GetPostAnalyticsAsResult(GetPostAnalyticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}/analytics"),
            [new TemplateParam("id", request.Id)],
            [
                new Param("granularity", request.Granularity),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
            ],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostsAnalyticsResponse>(),
            GetPostAnalyticsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List post comments (discussions)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CommentListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPostCommentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List comments on a post with cursor pagination. Comments are threaded; replies are returned alongside root comments.
    /// </remarks>
    public Task<CommentListEnvelope> ListPostComments(ListPostCommentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}/comments"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CommentListEnvelope>(),
            ListPostCommentsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List post comments (discussions)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CommentListEnvelope"/> of <see cref="ListPostCommentsError"/> instance.</returns>
    /// <remarks>
    /// List comments on a post with cursor pagination. Comments are threaded; replies are returned alongside root comments.
    /// </remarks>
    public Task<ApiResult<CommentListEnvelope, ListPostCommentsError>> ListPostCommentsAsResult(ListPostCommentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}/comments"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CommentListEnvelope>(),
            ListPostCommentsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List posts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPostsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List posts with optional platform, status, and date-range filters.
    /// </remarks>
    public Task<PostListEnvelope> ListPosts(ListPostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts"),
            [],
            [
                new Param("platform", request.Platform),
                new Param("status", request.Status),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostListEnvelope>(),
            ListPostsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List posts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostListEnvelope"/> of <see cref="ListPostsError"/> instance.</returns>
    /// <remarks>
    /// List posts with optional platform, status, and date-range filters.
    /// </remarks>
    public Task<ApiResult<PostListEnvelope, ListPostsError>> ListPostsAsResult(ListPostsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts"),
            [],
            [
                new Param("platform", request.Platform),
                new Param("status", request.Status),
                new Param("from", request.From?.ToIso8601()),
                new Param("to", request.To?.ToIso8601()),
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
            ],
            [
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PostListEnvelope>(),
            ListPostsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update mutable scheduled post fields
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PostEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing mutable scheduled post by id. Supply changed content, scheduled_at, timezone, or metadata in body. Overwrites those fields and re-enqueues publication unless approval is required; completed posts cannot be edited. Returns the updated post. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<PostEnvelope> UpdatePost(UpdatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostEnvelope>(),
            UpdatePostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update mutable scheduled post fields
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PostEnvelope"/> of <see cref="UpdatePostError"/> instance.</returns>
    /// <remarks>
    /// Update an existing mutable scheduled post by id. Supply changed content, scheduled_at, timezone, or metadata in body. Overwrites those fields and re-enqueues publication unless approval is required; completed posts cannot be edited. Returns the updated post. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<PostEnvelope, UpdatePostError>> UpdatePostAsResult(UpdatePostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
                new HeaderParam("x-aidelly-brand-id", request.XAidellyBrandId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PostEnvelope>(),
            UpdatePostError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a comment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CommentEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePostCommentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Edit a comment's text. Only the author can edit their own comments.
    /// </remarks>
    public Task<CommentEnvelope> UpdatePostComment(UpdatePostCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/posts/{id}/comments/{commentId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("commentId", request.CommentId)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CommentEnvelope>(),
            UpdatePostCommentError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a comment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CommentEnvelope"/> of <see cref="UpdatePostCommentError"/> instance.</returns>
    /// <remarks>
    /// Edit a comment's text. Only the author can edit their own comments.
    /// </remarks>
    public Task<ApiResult<CommentEnvelope, UpdatePostCommentError>> UpdatePostCommentAsResult(UpdatePostCommentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/posts/{id}/comments/{commentId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("commentId", request.CommentId)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CommentEnvelope>(),
            UpdatePostCommentError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
