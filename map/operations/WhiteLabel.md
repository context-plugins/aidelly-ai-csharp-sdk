<!-- Generated file — do not edit; regenerated with the SDK. -->

# WhiteLabel — operations

Accessor: `client.WhiteLabel` · Source: `src/AidellyAi/Api/WhiteLabel.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetWhiteLabelConfig

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWhiteLabelConfig(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `WhiteLabelConfigEnvelope`
- **Result**: `Task<ApiResult<WhiteLabelConfigEnvelope, GetWhiteLabelConfigError>> GetWhiteLabelConfigAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWhiteLabelConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WhiteLabelConfigEnvelope` | `src/AidellyAi/Models/WhiteLabelConfigEnvelope.cs` |
| `GetWhiteLabelConfigError` | `src/AidellyAi/Errors/GetWhiteLabelConfigError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateWhiteLabelConfig

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateWhiteLabelConfig(UpdateWhiteLabelConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `WhiteLabelConfigEnvelope`
- **Result**: `Task<ApiResult<WhiteLabelConfigEnvelope, UpdateWhiteLabelConfigError>> UpdateWhiteLabelConfigAsResult(UpdateWhiteLabelConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWhiteLabelConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWhiteLabelConfigRequest` | `src/AidellyAi/Requests/WhiteLabel/UpdateWhiteLabelConfigRequest.cs` |
| `WhiteLabelRequest` | `src/AidellyAi/Models/WhiteLabelRequest.cs` |
| `WhiteLabelConfigEnvelope` | `src/AidellyAi/Models/WhiteLabelConfigEnvelope.cs` |
| `UpdateWhiteLabelConfigError` | `src/AidellyAi/Errors/UpdateWhiteLabelConfigError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

