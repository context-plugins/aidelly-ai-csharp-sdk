<!-- Generated file — do not edit; regenerated with the SDK. -->

# ViralTrends — operations

Accessor: `client.ViralTrends` · Source: `src/AidellyAi/Api/ViralTrends.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListViralTrends

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListViralTrends(ListViralTrendsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListViralTrendsError>> ListViralTrendsAsResult(ListViralTrendsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListViralTrendsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListViralTrendsRequest` | `src/AidellyAi/Requests/ViralTrends/ListViralTrendsRequest.cs` |
| `StatusAidellyPublicViralTrendsApi` | `src/AidellyAi/Models/Enums/StatusAidellyPublicViralTrendsApi.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListViralTrendsError` | `src/AidellyAi/Errors/ListViralTrendsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

