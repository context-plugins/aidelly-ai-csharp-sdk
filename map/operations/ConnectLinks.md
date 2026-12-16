<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConnectLinks — operations

Accessor: `client.ConnectLinks` · Source: `src/AidellyAi/Api/ConnectLinks.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnectLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateConnectLink(CreateConnectLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, CreateConnectLinkError>> CreateConnectLinkAsResult(CreateConnectLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectLinkRequest` | `src/AidellyAi/Requests/ConnectLinks/CreateConnectLinkRequest.cs` |
| `ConnectLinksRequest` | `src/AidellyAi/Models/ConnectLinksRequest.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `CreateConnectLinkError` | `src/AidellyAi/Errors/CreateConnectLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListConnectLinkConnections

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListConnectLinkConnections(ListConnectLinkConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListConnectLinkConnectionsError>> ListConnectLinkConnectionsAsResult(ListConnectLinkConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectLinkConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectLinkConnectionsRequest` | `src/AidellyAi/Requests/ConnectLinks/ListConnectLinkConnectionsRequest.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListConnectLinkConnectionsError` | `src/AidellyAi/Errors/ListConnectLinkConnectionsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListConnectLinks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListConnectLinks(ListConnectLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListConnectLinksError>> ListConnectLinksAsResult(ListConnectLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectLinksRequest` | `src/AidellyAi/Requests/ConnectLinks/ListConnectLinksRequest.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListConnectLinksError` | `src/AidellyAi/Errors/ListConnectLinksError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RevokeConnectLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RevokeConnectLink(RevokeConnectLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, RevokeConnectLinkError>> RevokeConnectLinkAsResult(RevokeConnectLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeConnectLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeConnectLinkRequest` | `src/AidellyAi/Requests/ConnectLinks/RevokeConnectLinkRequest.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `RevokeConnectLinkError` | `src/AidellyAi/Errors/RevokeConnectLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateConnectLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateConnectLink(UpdateConnectLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, UpdateConnectLinkError>> UpdateConnectLinkAsResult(UpdateConnectLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectLinkRequest` | `src/AidellyAi/Requests/ConnectLinks/UpdateConnectLinkRequest.cs` |
| `ConnectLinksRequestUpdateConnectLink` | `src/AidellyAi/Models/ConnectLinksRequestUpdateConnectLink.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `UpdateConnectLinkError` | `src/AidellyAi/Errors/UpdateConnectLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

