<!-- Generated file — do not edit; regenerated with the SDK. -->

# Competitors — operations

Accessor: `client.Competitors` · Source: `src/AidellyAi/Api/Competitors.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddCompetitor

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `AddCompetitor(AddCompetitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, AddCompetitorError>> AddCompetitorAsResult(AddCompetitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddCompetitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddCompetitorRequest` | `src/AidellyAi/Requests/Competitors/AddCompetitorRequest.cs` |
| `CompetitorsRequest` | `src/AidellyAi/Models/CompetitorsRequest.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `AddCompetitorError` | `src/AidellyAi/Errors/AddCompetitorError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListCompetitors

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListCompetitors(ListCompetitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `include_archived` ← `IncludeArchived`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListCompetitorsError>> ListCompetitorsAsResult(ListCompetitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCompetitorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCompetitorsRequest` | `src/AidellyAi/Requests/Competitors/ListCompetitorsRequest.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListCompetitorsError` | `src/AidellyAi/Errors/ListCompetitorsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

