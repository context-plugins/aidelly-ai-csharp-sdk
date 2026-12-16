<!-- Generated file — do not edit; regenerated with the SDK. -->

# ScheduledPosts — operations

Accessor: `client.ScheduledPosts` · Source: `src/AidellyAi/Api/ScheduledPosts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelScheduledPost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CancelScheduledPost(CancelScheduledPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `ScheduledPostsResponseCancelScheduledPost`
- **Result**: `Task<ApiResult<ScheduledPostsResponseCancelScheduledPost, CancelScheduledPostError>> CancelScheduledPostAsResult(CancelScheduledPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelScheduledPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelScheduledPostRequest` | `src/AidellyAi/Requests/ScheduledPosts/CancelScheduledPostRequest.cs` |
| `ScheduledPostsResponseCancelScheduledPost` | `src/AidellyAi/Models/ScheduledPostsResponseCancelScheduledPost.cs` |
| `CancelScheduledPostError` | `src/AidellyAi/Errors/CancelScheduledPostError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### CreateScheduledPost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateScheduledPost(CreateScheduledPostOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `ScheduledPostsResponse`
- **Result**: `Task<ApiResult<ScheduledPostsResponse, CreateScheduledPostError>> CreateScheduledPostAsResult(CreateScheduledPostOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduledPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduledPostOperationRequest` | `src/AidellyAi/Requests/ScheduledPosts/CreateScheduledPostOperationRequest.cs` |
| `CreateScheduledPostRequest` | `src/AidellyAi/Models/CreateScheduledPostRequest.cs` |
| `ScheduledPostsResponse` | `src/AidellyAi/Models/ScheduledPostsResponse.cs` |
| `CreateScheduledPostError` | `src/AidellyAi/Errors/CreateScheduledPostError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetScheduledPost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetScheduledPost(GetScheduledPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ScheduledPostsResponse`
- **Result**: `Task<ApiResult<ScheduledPostsResponse, GetScheduledPostError>> GetScheduledPostAsResult(GetScheduledPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScheduledPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScheduledPostRequest` | `src/AidellyAi/Requests/ScheduledPosts/GetScheduledPostRequest.cs` |
| `ScheduledPostsResponse` | `src/AidellyAi/Models/ScheduledPostsResponse.cs` |
| `GetScheduledPostError` | `src/AidellyAi/Errors/GetScheduledPostError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListScheduledPosts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListScheduledPosts(ListScheduledPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `status` ← `Status`, `platform` ← `Platform`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `PostListEnvelope`
- **Result**: `Task<ApiResult<PostListEnvelope, RawError>> ListScheduledPostsAsResult(ListScheduledPostsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListScheduledPostsRequest` | `src/AidellyAi/Requests/ScheduledPosts/ListScheduledPostsRequest.cs` |
| `PostStatus` | `src/AidellyAi/Models/Enums/PostStatus.cs` |
| `Platform` | `src/AidellyAi/Models/Enums/Platform.cs` |
| `PostListEnvelope` | `src/AidellyAi/Models/PostListEnvelope.cs` |

### UpdateScheduledPost

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateScheduledPost(UpdateScheduledPostOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `ScheduledPostsResponseUpdateScheduledPost`
- **Result**: `Task<ApiResult<ScheduledPostsResponseUpdateScheduledPost, RawError>> UpdateScheduledPostAsResult(UpdateScheduledPostOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateScheduledPostOperationRequest` | `src/AidellyAi/Requests/ScheduledPosts/UpdateScheduledPostOperationRequest.cs` |
| `UpdateScheduledPostRequest` | `src/AidellyAi/Models/UpdateScheduledPostRequest.cs` |
| `ScheduledPostsResponseUpdateScheduledPost` | `src/AidellyAi/Models/ScheduledPostsResponseUpdateScheduledPost.cs` |

