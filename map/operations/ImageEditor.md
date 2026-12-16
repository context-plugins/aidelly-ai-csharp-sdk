<!-- Generated file — do not edit; regenerated with the SDK. -->

# ImageEditor — operations

Accessor: `client.ImageEditor` · Source: `src/AidellyAi/Api/ImageEditor.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListImageEditorOutputs

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListImageEditorOutputs(ListImageEditorOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `GenericListResponse`
- **Result**: `Task<ApiResult<GenericListResponse, ListImageEditorOutputsError>> ListImageEditorOutputsAsResult(ListImageEditorOutputsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListImageEditorOutputsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImageEditorOutputsRequest` | `src/AidellyAi/Requests/ImageEditor/ListImageEditorOutputsRequest.cs` |
| `GenericListResponse` | `src/AidellyAi/Models/GenericListResponse.cs` |
| `ListImageEditorOutputsError` | `src/AidellyAi/Errors/ListImageEditorOutputsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

