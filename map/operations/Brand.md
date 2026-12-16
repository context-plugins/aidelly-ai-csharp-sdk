<!-- Generated file — do not edit; regenerated with the SDK. -->

# Brand — operations

Accessor: `client.Brand` · Source: `src/AidellyAi/Api/Brand.cs` · 16 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddBrainDocument

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `AddBrainDocument(AddBrainDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, AddBrainDocumentError>> AddBrainDocumentAsResult(AddBrainDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddBrainDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 413, 415, 422, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddBrainDocumentRequest` | `src/AidellyAi/Requests/Brand/AddBrainDocumentRequest.cs` |
| `BrainDocumentsRequest` | `src/AidellyAi/Models/BrainDocumentsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `AddBrainDocumentError` | `src/AidellyAi/Errors/AddBrainDocumentError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### AddBrainEntry

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `AddBrainEntry(AddBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, AddBrainEntryError>> AddBrainEntryAsResult(AddBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddBrainEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 422, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddBrainEntryRequest` | `src/AidellyAi/Requests/Brand/AddBrainEntryRequest.cs` |
| `BrainEntriesRequest` | `src/AidellyAi/Models/BrainEntriesRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `AddBrainEntryError` | `src/AidellyAi/Errors/AddBrainEntryError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ArchiveBrainEntry

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ArchiveBrainEntry(ArchiveBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ArchiveBrainEntryError>> ArchiveBrainEntryAsResult(ArchiveBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ArchiveBrainEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArchiveBrainEntryRequest` | `src/AidellyAi/Requests/Brand/ArchiveBrainEntryRequest.cs` |
| `BrainEntriesArchiveRequest` | `src/AidellyAi/Models/BrainEntriesArchiveRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ArchiveBrainEntryError` | `src/AidellyAi/Errors/ArchiveBrainEntryError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### CompleteBrainDocumentUpload

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CompleteBrainDocumentUpload(CompleteBrainDocumentUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UploadId`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, CompleteBrainDocumentUploadError>> CompleteBrainDocumentUploadAsResult(CompleteBrainDocumentUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteBrainDocumentUploadError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409, 410, 413, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteBrainDocumentUploadRequest` | `src/AidellyAi/Requests/Brand/CompleteBrainDocumentUploadRequest.cs` |
| `BrainDocumentsCompleteRequest` | `src/AidellyAi/Models/BrainDocumentsCompleteRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `CompleteBrainDocumentUploadError` | `src/AidellyAi/Errors/CompleteBrainDocumentUploadError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### CreateBrainDocumentUploadUrl

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateBrainDocumentUploadUrl(CreateBrainDocumentUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, CreateBrainDocumentUploadUrlError>> CreateBrainDocumentUploadUrlAsResult(CreateBrainDocumentUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBrainDocumentUploadUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 413, 429, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBrainDocumentUploadUrlRequest` | `src/AidellyAi/Requests/Brand/CreateBrainDocumentUploadUrlRequest.cs` |
| `BrainDocumentsUploadUrlRequest` | `src/AidellyAi/Models/BrainDocumentsUploadUrlRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `CreateBrainDocumentUploadUrlError` | `src/AidellyAi/Errors/CreateBrainDocumentUploadUrlError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteBrainDocument

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteBrainDocument(DeleteBrainDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, DeleteBrainDocumentError>> DeleteBrainDocumentAsResult(DeleteBrainDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteBrainDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBrainDocumentRequest` | `src/AidellyAi/Requests/Brand/DeleteBrainDocumentRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `DeleteBrainDocumentError` | `src/AidellyAi/Errors/DeleteBrainDocumentError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetBrainContext

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBrainContext(GetBrainContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `topic` ← `Topic`, `platform` ← `Platform`, `purpose` ← `Purpose`, `token_budget` ← `TokenBudget`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetBrainContextError>> GetBrainContextAsResult(GetBrainContextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBrainContextError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrainContextRequest` | `src/AidellyAi/Requests/Brand/GetBrainContextRequest.cs` |
| `Purpose` | `src/AidellyAi/Models/Enums/Purpose.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetBrainContextError` | `src/AidellyAi/Errors/GetBrainContextError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetBrainDocument

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBrainDocument(GetBrainDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `offset` ← `Offset`, `max_chars` ← `MaxChars`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetBrainDocumentError>> GetBrainDocumentAsResult(GetBrainDocumentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBrainDocumentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrainDocumentRequest` | `src/AidellyAi/Requests/Brand/GetBrainDocumentRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetBrainDocumentError` | `src/AidellyAi/Errors/GetBrainDocumentError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetBrainEntry

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBrainEntry(GetBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetBrainEntryError>> GetBrainEntryAsResult(GetBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBrainEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrainEntryRequest` | `src/AidellyAi/Requests/Brand/GetBrainEntryRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetBrainEntryError` | `src/AidellyAi/Errors/GetBrainEntryError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetBrandProfile

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBrandProfile(GetBrandProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BrandProfileResponseWithSuccess`
- **Result**: `Task<ApiResult<BrandProfileResponseWithSuccess, GetBrandProfileError>> GetBrandProfileAsResult(GetBrandProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBrandProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrandProfileRequest` | `src/AidellyAi/Requests/Brand/GetBrandProfileRequest.cs` |
| `BrandProfileResponseWithSuccess` | `src/AidellyAi/Models/BrandProfileResponseWithSuccess.cs` |
| `GetBrandProfileError` | `src/AidellyAi/Errors/GetBrandProfileError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetBrandSettingsContext

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBrandSettingsContext(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetBrandSettingsContextError>> GetBrandSettingsContextAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBrandSettingsContextError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetBrandSettingsContextError` | `src/AidellyAi/Errors/GetBrandSettingsContextError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListBrainDocuments

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListBrainDocuments(ListBrainDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `document_type` ← `DocumentType`, `status` ← `Status`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListBrainDocumentsError>> ListBrainDocumentsAsResult(ListBrainDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBrainDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrainDocumentsRequest` | `src/AidellyAi/Requests/Brand/ListBrainDocumentsRequest.cs` |
| `DocumentType` | `src/AidellyAi/Models/Enums/DocumentType.cs` |
| `StatusListBrainDocuments` | `src/AidellyAi/Models/Enums/StatusListBrainDocuments.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListBrainDocumentsError` | `src/AidellyAi/Errors/ListBrainDocumentsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListBrainEntries

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListBrainEntries(ListBrainEntriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `scope` ← `Scope`, `status` ← `Status`, `types` ← `Types`, `q` ← `Q`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListBrainEntriesError>> ListBrainEntriesAsResult(ListBrainEntriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBrainEntriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrainEntriesRequest` | `src/AidellyAi/Requests/Brand/ListBrainEntriesRequest.cs` |
| `ScopeListBrainEntries` | `src/AidellyAi/Models/Enums/ScopeListBrainEntries.cs` |
| `Status` | `src/AidellyAi/Models/Enums/Status.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListBrainEntriesError` | `src/AidellyAi/Errors/ListBrainEntriesError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### SearchBrain

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `SearchBrain(SearchBrainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `q` ← `Q`, `scope` ← `Scope`, `types` ← `Types`, `limit` ← `Limit`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, SearchBrainError>> SearchBrainAsResult(SearchBrainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchBrainError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchBrainRequest` | `src/AidellyAi/Requests/Brand/SearchBrainRequest.cs` |
| `Scope` | `src/AidellyAi/Models/Enums/Scope.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `SearchBrainError` | `src/AidellyAi/Errors/SearchBrainError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateBrainEntry

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateBrainEntry(UpdateBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, UpdateBrainEntryError>> UpdateBrainEntryAsResult(UpdateBrainEntryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBrainEntryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409, 422, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrainEntryRequest` | `src/AidellyAi/Requests/Brand/UpdateBrainEntryRequest.cs` |
| `BrainEntriesRequestUpdateBrainEntry` | `src/AidellyAi/Models/BrainEntriesRequestUpdateBrainEntry.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `UpdateBrainEntryError` | `src/AidellyAi/Errors/UpdateBrainEntryError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateBrandProfile

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateBrandProfile(UpdateBrandProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `BrandProfileResponseWithSuccess`
- **Result**: `Task<ApiResult<BrandProfileResponseWithSuccess, UpdateBrandProfileError>> UpdateBrandProfileAsResult(UpdateBrandProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateBrandProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrandProfileRequest` | `src/AidellyAi/Requests/Brand/UpdateBrandProfileRequest.cs` |
| `BrandProfileRequest` | `src/AidellyAi/Models/BrandProfileRequest.cs` |
| `BrandProfileResponseWithSuccess` | `src/AidellyAi/Models/BrandProfileResponseWithSuccess.cs` |
| `UpdateBrandProfileError` | `src/AidellyAi/Errors/UpdateBrandProfileError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

