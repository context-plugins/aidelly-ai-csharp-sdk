<!-- Generated file — do not edit; regenerated with the SDK. -->

# Bio — operations

Accessor: `client.Bio` · Source: `src/AidellyAi/Api/Bio.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBioPage

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBioPage(GetBioPageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GenericResponse`
- **Result**: `Task<ApiResult<GenericResponse, GetBioPageError>> GetBioPageAsResult(GetBioPageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBioPageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBioPageRequest` | `src/AidellyAi/Requests/Bio/GetBioPageRequest.cs` |
| `GenericResponse` | `src/AidellyAi/Models/GenericResponse.cs` |
| `GetBioPageError` | `src/AidellyAi/Errors/GetBioPageError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

