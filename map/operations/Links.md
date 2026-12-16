<!-- Generated file — do not edit; regenerated with the SDK. -->

# Links — operations

Accessor: `client.Links` · Source: `src/AidellyAi/Api/Links.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateShortLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateShortLink(CreateShortLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, CreateShortLinkError>> CreateShortLinkAsResult(CreateShortLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateShortLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateShortLinkRequest` | `src/AidellyAi/Requests/Links/CreateShortLinkRequest.cs` |
| `LinksRequest` | `src/AidellyAi/Models/LinksRequest.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `CreateShortLinkError` | `src/AidellyAi/Errors/CreateShortLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteShortLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteShortLink(DeleteShortLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `LinksResponse`
- **Result**: `Task<ApiResult<LinksResponse, DeleteShortLinkError>> DeleteShortLinkAsResult(DeleteShortLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteShortLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteShortLinkRequest` | `src/AidellyAi/Requests/Links/DeleteShortLinkRequest.cs` |
| `LinksResponse` | `src/AidellyAi/Models/LinksResponse.cs` |
| `DeleteShortLinkError` | `src/AidellyAi/Errors/DeleteShortLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListShortLinks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListShortLinks(ListShortLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `active_only` ← `ActiveOnly`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListShortLinksError>> ListShortLinksAsResult(ListShortLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListShortLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListShortLinksRequest` | `src/AidellyAi/Requests/Links/ListShortLinksRequest.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListShortLinksError` | `src/AidellyAi/Errors/ListShortLinksError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

