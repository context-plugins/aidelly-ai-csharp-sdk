<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReportLinks — operations

Accessor: `client.ReportLinks` · Source: `src/AidellyAi/Api/ReportLinks.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReportLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateReportLink(CreateReportLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `ReportLinksResponseCreateReportLink`
- **Result**: `Task<ApiResult<ReportLinksResponseCreateReportLink, CreateReportLinkError>> CreateReportLinkAsResult(CreateReportLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReportLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReportLinkRequest` | `src/AidellyAi/Requests/ReportLinks/CreateReportLinkRequest.cs` |
| `ReportLinksRequest` | `src/AidellyAi/Models/ReportLinksRequest.cs` |
| `ReportLinksResponseCreateReportLink` | `src/AidellyAi/Models/ReportLinksResponseCreateReportLink.cs` |
| `CreateReportLinkError` | `src/AidellyAi/Errors/CreateReportLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListReportLinks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListReportLinks(ListReportLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `mode` ← `Mode`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ReportLinksResponse`
- **Result**: `Task<ApiResult<ReportLinksResponse, ListReportLinksError>> ListReportLinksAsResult(ListReportLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReportLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReportLinksRequest` | `src/AidellyAi/Requests/ReportLinks/ListReportLinksRequest.cs` |
| `ModeAidellyPublicReportLinksApi` | `src/AidellyAi/Models/Enums/ModeAidellyPublicReportLinksApi.cs` |
| `ReportLinksResponse` | `src/AidellyAi/Models/ReportLinksResponse.cs` |
| `ListReportLinksError` | `src/AidellyAi/Errors/ListReportLinksError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RevokeReportLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RevokeReportLink(RevokeReportLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `ReportLinksResponseRevokeReportLink`
- **Result**: `Task<ApiResult<ReportLinksResponseRevokeReportLink, RevokeReportLinkError>> RevokeReportLinkAsResult(RevokeReportLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeReportLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeReportLinkRequest` | `src/AidellyAi/Requests/ReportLinks/RevokeReportLinkRequest.cs` |
| `ReportLinksResponseRevokeReportLink` | `src/AidellyAi/Models/ReportLinksResponseRevokeReportLink.cs` |
| `RevokeReportLinkError` | `src/AidellyAi/Errors/RevokeReportLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

