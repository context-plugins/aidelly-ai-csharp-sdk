<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientReviewLinks — operations

Accessor: `client.ClientReviewLinks` · Source: `src/AidellyAi/Api/ClientReviewLinks.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateClientReviewLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateClientReviewLink(CreateClientReviewLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `ClientReviewLinksResponseCreateClientReviewLink`
- **Result**: `Task<ApiResult<ClientReviewLinksResponseCreateClientReviewLink, CreateClientReviewLinkError>> CreateClientReviewLinkAsResult(CreateClientReviewLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateClientReviewLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateClientReviewLinkRequest` | `src/AidellyAi/Requests/ClientReviewLinks/CreateClientReviewLinkRequest.cs` |
| `ClientReviewLinksRequest` | `src/AidellyAi/Models/ClientReviewLinksRequest.cs` |
| `ClientReviewLinksResponseCreateClientReviewLink` | `src/AidellyAi/Models/ClientReviewLinksResponseCreateClientReviewLink.cs` |
| `CreateClientReviewLinkError` | `src/AidellyAi/Errors/CreateClientReviewLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListClientReviewLinks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListClientReviewLinks(ListClientReviewLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ClientReviewLinksResponse`
- **Result**: `Task<ApiResult<ClientReviewLinksResponse, ListClientReviewLinksError>> ListClientReviewLinksAsResult(ListClientReviewLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClientReviewLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClientReviewLinksRequest` | `src/AidellyAi/Requests/ClientReviewLinks/ListClientReviewLinksRequest.cs` |
| `ClientReviewLinksResponse` | `src/AidellyAi/Models/ClientReviewLinksResponse.cs` |
| `ListClientReviewLinksError` | `src/AidellyAi/Errors/ListClientReviewLinksError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RevokeClientReviewLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RevokeClientReviewLink(RevokeClientReviewLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `ClientReviewLinksResponseRevokeClientReviewLink`
- **Result**: `Task<ApiResult<ClientReviewLinksResponseRevokeClientReviewLink, RevokeClientReviewLinkError>> RevokeClientReviewLinkAsResult(RevokeClientReviewLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeClientReviewLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeClientReviewLinkRequest` | `src/AidellyAi/Requests/ClientReviewLinks/RevokeClientReviewLinkRequest.cs` |
| `ClientReviewLinksResponseRevokeClientReviewLink` | `src/AidellyAi/Models/ClientReviewLinksResponseRevokeClientReviewLink.cs` |
| `RevokeClientReviewLinkError` | `src/AidellyAi/Errors/RevokeClientReviewLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

