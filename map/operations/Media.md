<!-- Generated file — do not edit; regenerated with the SDK. -->

# Media — operations

Accessor: `client.Media` · Source: `src/AidellyAi/Api/Media.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMediaUploadUrl

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateMediaUploadUrl(CreateMediaUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `MediaUploadEnvelope`
- **Result**: `Task<ApiResult<MediaUploadEnvelope, CreateMediaUploadUrlError>> CreateMediaUploadUrlAsResult(CreateMediaUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMediaUploadUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMediaUploadUrlRequest` | `src/AidellyAi/Requests/Media/CreateMediaUploadUrlRequest.cs` |
| `MediaUploadUrlRequest` | `src/AidellyAi/Models/MediaUploadUrlRequest.cs` |
| `MediaUploadEnvelope` | `src/AidellyAi/Models/MediaUploadEnvelope.cs` |
| `CreateMediaUploadUrlError` | `src/AidellyAi/Errors/CreateMediaUploadUrlError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UploadMedia

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UploadMedia(UploadMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `MediaDirectUploadEnvelope`
- **Result**: `Task<ApiResult<MediaDirectUploadEnvelope, UploadMediaError>> UploadMediaAsResult(UploadMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadMediaRequest` | `src/AidellyAi/Requests/Media/UploadMediaRequest.cs` |
| `MediaDirectUploadRequest` | `src/AidellyAi/Models/MediaDirectUploadRequest.cs` |
| `MediaDirectUploadEnvelope` | `src/AidellyAi/Models/MediaDirectUploadEnvelope.cs` |
| `UploadMediaError` | `src/AidellyAi/Errors/UploadMediaError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

