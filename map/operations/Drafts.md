<!-- Generated file — do not edit; regenerated with the SDK. -->

# Drafts — operations

Accessor: `client.Drafts` · Source: `src/AidellyAi/Api/Drafts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDraft

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateDraft(CreateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `DraftEnvelope`
- **Result**: `Task<ApiResult<DraftEnvelope, CreateDraftError>> CreateDraftAsResult(CreateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDraftError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDraftRequest` | `src/AidellyAi/Requests/Drafts/CreateDraftRequest.cs` |
| `DraftsRequest` | `src/AidellyAi/Models/DraftsRequest.cs` |
| `DraftEnvelope` | `src/AidellyAi/Models/DraftEnvelope.cs` |
| `CreateDraftError` | `src/AidellyAi/Errors/CreateDraftError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteDraft

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteDraft(DeleteDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `GenericDeleteResponse`
- **Result**: `Task<ApiResult<GenericDeleteResponse, DeleteDraftError>> DeleteDraftAsResult(DeleteDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDraftError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDraftRequest` | `src/AidellyAi/Requests/Drafts/DeleteDraftRequest.cs` |
| `GenericDeleteResponse` | `src/AidellyAi/Models/GenericDeleteResponse.cs` |
| `DeleteDraftError` | `src/AidellyAi/Errors/DeleteDraftError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetDraft

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetDraft(GetDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DraftEnvelope`
- **Result**: `Task<ApiResult<DraftEnvelope, GetDraftError>> GetDraftAsResult(GetDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDraftError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDraftRequest` | `src/AidellyAi/Requests/Drafts/GetDraftRequest.cs` |
| `DraftEnvelope` | `src/AidellyAi/Models/DraftEnvelope.cs` |
| `GetDraftError` | `src/AidellyAi/Errors/GetDraftError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListDrafts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListDrafts(ListDraftsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `platform` ← `Platform`, `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `DraftListEnvelope`
- **Result**: `Task<ApiResult<DraftListEnvelope, ListDraftsError>> ListDraftsAsResult(ListDraftsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDraftsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDraftsRequest` | `src/AidellyAi/Requests/Drafts/ListDraftsRequest.cs` |
| `DraftListEnvelope` | `src/AidellyAi/Models/DraftListEnvelope.cs` |
| `ListDraftsError` | `src/AidellyAi/Errors/ListDraftsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateDraft

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateDraft(UpdateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `DraftEnvelope`
- **Result**: `Task<ApiResult<DraftEnvelope, UpdateDraftError>> UpdateDraftAsResult(UpdateDraftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDraftError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDraftRequest` | `src/AidellyAi/Requests/Drafts/UpdateDraftRequest.cs` |
| `DraftsRequestUpdateDraft` | `src/AidellyAi/Models/DraftsRequestUpdateDraft.cs` |
| `DraftEnvelope` | `src/AidellyAi/Models/DraftEnvelope.cs` |
| `UpdateDraftError` | `src/AidellyAi/Errors/UpdateDraftError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

