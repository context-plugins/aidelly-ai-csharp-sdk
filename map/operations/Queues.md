<!-- Generated file — do not edit; regenerated with the SDK. -->

# Queues — operations

Accessor: `client.Queues` · Source: `src/AidellyAi/Api/Queues.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddQueueItems

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `AddQueueItems(AddQueueItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `QueuesItemsResponse`
- **Result**: `Task<ApiResult<QueuesItemsResponse, AddQueueItemsError>> AddQueueItemsAsResult(AddQueueItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddQueueItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddQueueItemsRequest` | `src/AidellyAi/Requests/Queues/AddQueueItemsRequest.cs` |
| `QueuesItemsRequest` | `src/AidellyAi/Models/QueuesItemsRequest.cs` |
| `QueuesItemsResponse` | `src/AidellyAi/Models/QueuesItemsResponse.cs` |
| `AddQueueItemsError` | `src/AidellyAi/Errors/AddQueueItemsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### CreateQueue

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateQueue(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `QueuesResponseCreateQueue`
- **Result**: `Task<ApiResult<QueuesResponseCreateQueue, CreateQueueError>> CreateQueueAsResult(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueueRequest` | `src/AidellyAi/Requests/Queues/CreateQueueRequest.cs` |
| `QueuesRequest` | `src/AidellyAi/Models/QueuesRequest.cs` |
| `QueuesResponseCreateQueue` | `src/AidellyAi/Models/QueuesResponseCreateQueue.cs` |
| `CreateQueueError` | `src/AidellyAi/Errors/CreateQueueError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListQueues

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListQueues(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `QueuesResponse`
- **Result**: `Task<ApiResult<QueuesResponse, ListQueuesError>> ListQueuesAsResult(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueuesRequest` | `src/AidellyAi/Requests/Queues/ListQueuesRequest.cs` |
| `QueuesResponse` | `src/AidellyAi/Models/QueuesResponse.cs` |
| `ListQueuesError` | `src/AidellyAi/Errors/ListQueuesError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

