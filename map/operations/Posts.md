<!-- Generated file — do not edit; regenerated with the SDK. -->

# Posts — operations

Accessor: `client.Posts` · Source: `src/AidellyAi/Api/Posts.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkCreatePosts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `BulkCreatePosts(BulkCreatePostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `BulkPostsEnvelope`
- **Result**: `Task<ApiResult<BulkPostsEnvelope, BulkCreatePostsError>> BulkCreatePostsAsResult(BulkCreatePostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BulkCreatePostsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkCreatePostsRequest` | `src/AidellyAi/Requests/Posts/BulkCreatePostsRequest.cs` |
| `PostsBulkRequest` | `src/AidellyAi/Models/PostsBulkRequest.cs` |
| `BulkPostsEnvelope` | `src/AidellyAi/Models/BulkPostsEnvelope.cs` |
| `BulkCreatePostsError` | `src/AidellyAi/Errors/BulkCreatePostsError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### CancelPost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CancelPost(CancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `PostEnvelope`
- **Result**: `Task<ApiResult<PostEnvelope, CancelPostError>> CancelPostAsResult(CancelPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelPostRequest` | `src/AidellyAi/Requests/Posts/CancelPostRequest.cs` |
| `PostEnvelope` | `src/AidellyAi/Models/PostEnvelope.cs` |
| `CancelPostError` | `src/AidellyAi/Errors/CancelPostError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### CreatePost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreatePost(CreatePostOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `PostEnvelope`
- **Result**: `Task<ApiResult<PostEnvelope, CreatePostError>> CreatePostAsResult(CreatePostOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePostOperationRequest` | `src/AidellyAi/Requests/Posts/CreatePostOperationRequest.cs` |
| `CreatePostRequest` | `src/AidellyAi/Models/CreatePostRequest.cs` |
| `PostEnvelope` | `src/AidellyAi/Models/PostEnvelope.cs` |
| `CreatePostError` | `src/AidellyAi/Errors/CreatePostError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### CreatePostComment

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreatePostComment(CreatePostCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `CommentEnvelope`
- **Result**: `Task<ApiResult<CommentEnvelope, CreatePostCommentError>> CreatePostCommentAsResult(CreatePostCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePostCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePostCommentRequest` | `src/AidellyAi/Requests/Posts/CreatePostCommentRequest.cs` |
| `PostsCommentsRequest` | `src/AidellyAi/Models/PostsCommentsRequest.cs` |
| `CommentEnvelope` | `src/AidellyAi/Models/CommentEnvelope.cs` |
| `CreatePostCommentError` | `src/AidellyAi/Errors/CreatePostCommentError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### DeletePostComment

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeletePostComment(DeletePostCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `CommentId`, `IdempotencyKey`
- **Returns**: `PostsCommentsResponse`
- **Result**: `Task<ApiResult<PostsCommentsResponse, DeletePostCommentError>> DeletePostCommentAsResult(DeletePostCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePostCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePostCommentRequest` | `src/AidellyAi/Requests/Posts/DeletePostCommentRequest.cs` |
| `PostsCommentsResponse` | `src/AidellyAi/Models/PostsCommentsResponse.cs` |
| `DeletePostCommentError` | `src/AidellyAi/Errors/DeletePostCommentError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### GetPost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetPost(GetPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PostEnvelope`
- **Result**: `Task<ApiResult<PostEnvelope, GetPostError>> GetPostAsResult(GetPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPostRequest` | `src/AidellyAi/Requests/Posts/GetPostRequest.cs` |
| `PostEnvelope` | `src/AidellyAi/Models/PostEnvelope.cs` |
| `GetPostError` | `src/AidellyAi/Errors/GetPostError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### GetPostAnalytics

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetPostAnalytics(GetPostAnalyticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `granularity` ← `Granularity`, `from` ← `From`, `to` ← `To`
- **Returns**: `PostsAnalyticsResponse`
- **Result**: `Task<ApiResult<PostsAnalyticsResponse, GetPostAnalyticsError>> GetPostAnalyticsAsResult(GetPostAnalyticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPostAnalyticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPostAnalyticsRequest` | `src/AidellyAi/Requests/Posts/GetPostAnalyticsRequest.cs` |
| `Granularity` | `src/AidellyAi/Models/Enums/Granularity.cs` |
| `PostsAnalyticsResponse` | `src/AidellyAi/Models/PostsAnalyticsResponse.cs` |
| `GetPostAnalyticsError` | `src/AidellyAi/Errors/GetPostAnalyticsError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### ListPostComments

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPostComments(ListPostCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `CommentListEnvelope`
- **Result**: `Task<ApiResult<CommentListEnvelope, ListPostCommentsError>> ListPostCommentsAsResult(ListPostCommentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPostCommentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPostCommentsRequest` | `src/AidellyAi/Requests/Posts/ListPostCommentsRequest.cs` |
| `CommentListEnvelope` | `src/AidellyAi/Models/CommentListEnvelope.cs` |
| `ListPostCommentsError` | `src/AidellyAi/Errors/ListPostCommentsError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### ListPosts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPosts(ListPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `platform` ← `Platform`, `status` ← `Status`, `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `PostListEnvelope`
- **Result**: `Task<ApiResult<PostListEnvelope, ListPostsError>> ListPostsAsResult(ListPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPostsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPostsRequest` | `src/AidellyAi/Requests/Posts/ListPostsRequest.cs` |
| `Platform` | `src/AidellyAi/Models/Enums/Platform.cs` |
| `PostStatus` | `src/AidellyAi/Models/Enums/PostStatus.cs` |
| `PostListEnvelope` | `src/AidellyAi/Models/PostListEnvelope.cs` |
| `ListPostsError` | `src/AidellyAi/Errors/ListPostsError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### UpdatePost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdatePost(UpdatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `PostEnvelope`
- **Result**: `Task<ApiResult<PostEnvelope, UpdatePostError>> UpdatePostAsResult(UpdatePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePostRequest` | `src/AidellyAi/Requests/Posts/UpdatePostRequest.cs` |
| `PostEnvelope` | `src/AidellyAi/Models/PostEnvelope.cs` |
| `UpdatePostError` | `src/AidellyAi/Errors/UpdatePostError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

### UpdatePostComment

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdatePostComment(UpdatePostCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `CommentId`, `IdempotencyKey`, `Body`
- **Returns**: `CommentEnvelope`
- **Result**: `Task<ApiResult<CommentEnvelope, UpdatePostCommentError>> UpdatePostCommentAsResult(UpdatePostCommentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePostCommentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePostCommentRequest` | `src/AidellyAi/Requests/Posts/UpdatePostCommentRequest.cs` |
| `PostsCommentsRequestUpdatePostComment` | `src/AidellyAi/Models/PostsCommentsRequestUpdatePostComment.cs` |
| `CommentEnvelope` | `src/AidellyAi/Models/CommentEnvelope.cs` |
| `UpdatePostCommentError` | `src/AidellyAi/Errors/UpdatePostCommentError.cs` |
| `ErrorEnvelopeAidellyPublicPostsApi` | `src/AidellyAi/Models/ErrorEnvelopeAidellyPublicPostsApi.cs` |

