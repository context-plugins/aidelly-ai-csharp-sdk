<!-- Generated file — do not edit; regenerated with the SDK. -->

# DestinationPresets — operations

Accessor: `client.DestinationPresets` · Source: `src/AidellyAi/Api/DestinationPresets.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDestinationPreset

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateDestinationPreset(CreateDestinationPresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `DestinationPresetsResponseCreateDestinationPreset`
- **Result**: `Task<ApiResult<DestinationPresetsResponseCreateDestinationPreset, CreateDestinationPresetError>> CreateDestinationPresetAsResult(CreateDestinationPresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDestinationPresetError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 422, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDestinationPresetRequest` | `src/AidellyAi/Requests/DestinationPresets/CreateDestinationPresetRequest.cs` |
| `DestinationPresetsRequest` | `src/AidellyAi/Models/DestinationPresetsRequest.cs` |
| `DestinationPresetsResponseCreateDestinationPreset` | `src/AidellyAi/Models/DestinationPresetsResponseCreateDestinationPreset.cs` |
| `CreateDestinationPresetError` | `src/AidellyAi/Errors/CreateDestinationPresetError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListDestinationPresets

- **Auth**: `options.BearerAuth`
- **Signature**: `ListDestinationPresets(ListDestinationPresetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `DestinationPresetsResponse`
- **Result**: `Task<ApiResult<DestinationPresetsResponse, ListDestinationPresetsError>> ListDestinationPresetsAsResult(ListDestinationPresetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDestinationPresetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDestinationPresetsRequest` | `src/AidellyAi/Requests/DestinationPresets/ListDestinationPresetsRequest.cs` |
| `DestinationPresetsResponse` | `src/AidellyAi/Models/DestinationPresetsResponse.cs` |
| `ListDestinationPresetsError` | `src/AidellyAi/Errors/ListDestinationPresetsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### PreviewDestinationPreset

- **Auth**: `options.BearerAuth`
- **Signature**: `PreviewDestinationPreset(PreviewDestinationPresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `DestinationPresetsPreviewResponse`
- **Result**: `Task<ApiResult<DestinationPresetsPreviewResponse, PreviewDestinationPresetError>> PreviewDestinationPresetAsResult(PreviewDestinationPresetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PreviewDestinationPresetError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreviewDestinationPresetRequest` | `src/AidellyAi/Requests/DestinationPresets/PreviewDestinationPresetRequest.cs` |
| `DestinationPresetsPreviewRequest` | `src/AidellyAi/Models/DestinationPresetsPreviewRequest.cs` |
| `DestinationPresetsPreviewResponse` | `src/AidellyAi/Models/DestinationPresetsPreviewResponse.cs` |
| `PreviewDestinationPresetError` | `src/AidellyAi/Errors/PreviewDestinationPresetError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

