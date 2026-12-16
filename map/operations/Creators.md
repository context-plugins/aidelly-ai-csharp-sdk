<!-- Generated file — do not edit; regenerated with the SDK. -->

# Creators — operations

Accessor: `client.Creators` · Source: `src/AidellyAi/Api/Creators.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddCreator

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `AddCreator(AddCreatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, AddCreatorError>> AddCreatorAsResult(AddCreatorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddCreatorError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddCreatorRequest` | `src/AidellyAi/Requests/Creators/AddCreatorRequest.cs` |
| `CreatorsRequest` | `src/AidellyAi/Models/CreatorsRequest.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `AddCreatorError` | `src/AidellyAi/Errors/AddCreatorError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListCreators

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListCreators(ListCreatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `include_archived` ← `IncludeArchived`, `platform` ← `Platform`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListCreatorsError>> ListCreatorsAsResult(ListCreatorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCreatorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCreatorsRequest` | `src/AidellyAi/Requests/Creators/ListCreatorsRequest.cs` |
| `PlatformAidellyPublicCreatorsApi` | `src/AidellyAi/Models/Enums/PlatformAidellyPublicCreatorsApi.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListCreatorsError` | `src/AidellyAi/Errors/ListCreatorsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

