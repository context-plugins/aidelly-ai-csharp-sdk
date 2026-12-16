<!-- Generated file — do not edit; regenerated with the SDK. -->

# Connections — operations

Accessor: `client.Connections` · Source: `src/AidellyAi/Api/Connections.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListSocialConnections

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListSocialConnections(ListSocialConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SocialConnectionsEnvelope`
- **Result**: `Task<ApiResult<SocialConnectionsEnvelope, ListSocialConnectionsError>> ListSocialConnectionsAsResult(ListSocialConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSocialConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSocialConnectionsRequest` | `src/AidellyAi/Requests/Connections/ListSocialConnectionsRequest.cs` |
| `SocialConnectionsEnvelope` | `src/AidellyAi/Models/SocialConnectionsEnvelope.cs` |
| `ListSocialConnectionsError` | `src/AidellyAi/Errors/ListSocialConnectionsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

