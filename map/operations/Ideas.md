<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ideas — operations

Accessor: `client.Ideas` · Source: `src/AidellyAi/Api/Ideas.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIdea

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateIdea(CreateIdeaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`
- **Returns**: `IdeaEnvelope`
- **Result**: `Task<ApiResult<IdeaEnvelope, CreateIdeaError>> CreateIdeaAsResult(CreateIdeaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIdeaError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdeaOperationRequest` | `src/AidellyAi/Requests/Ideas/CreateIdeaOperationRequest.cs` |
| `CreateIdeaRequest` | `src/AidellyAi/Models/CreateIdeaRequest.cs` |
| `IdeaEnvelope` | `src/AidellyAi/Models/IdeaEnvelope.cs` |
| `CreateIdeaError` | `src/AidellyAi/Errors/CreateIdeaError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListIdeas

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListIdeas(ListIdeasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `include_archived` ← `IncludeArchived`
- **Returns**: `IdeaListEnvelope`
- **Result**: `Task<ApiResult<IdeaListEnvelope, ListIdeasError>> ListIdeasAsResult(ListIdeasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIdeasError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdeasRequest` | `src/AidellyAi/Requests/Ideas/ListIdeasRequest.cs` |
| `IdeaListEnvelope` | `src/AidellyAi/Models/IdeaListEnvelope.cs` |
| `ListIdeasError` | `src/AidellyAi/Errors/ListIdeasError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

