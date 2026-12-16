<!-- Generated file — do not edit; regenerated with the SDK. -->

# Photos — operations

Accessor: `client.Photos` · Source: `src/AidellyAi/Api/Photos.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePhoto

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreatePhoto(CreatePhotoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `CreatePhotoResponse`
- **Result**: `Task<ApiResult<CreatePhotoResponse, CreatePhotoError>> CreatePhotoAsResult(CreatePhotoOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePhotoError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500, 502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePhotoOperationRequest` | `src/AidellyAi/Requests/Photos/CreatePhotoOperationRequest.cs` |
| `CreatePhotoRequest` | `src/AidellyAi/Models/CreatePhotoRequest.cs` |
| `CreatePhotoResponse` | `src/AidellyAi/Models/CreatePhotoResponse.cs` |
| `CreatePhotoError` | `src/AidellyAi/Errors/CreatePhotoError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

