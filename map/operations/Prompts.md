<!-- Generated file — do not edit; regenerated with the SDK. -->

# Prompts — operations

Accessor: `client.Prompts` · Source: `src/AidellyAi/Api/Prompts.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListPrompts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPrompts(ListPromptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListPromptsError>> ListPromptsAsResult(ListPromptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPromptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPromptsRequest` | `src/AidellyAi/Requests/Prompts/ListPromptsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListPromptsError` | `src/AidellyAi/Errors/ListPromptsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RunPrompt

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RunPrompt(RunPromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, RunPromptError>> RunPromptAsResult(RunPromptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RunPromptError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunPromptRequest` | `src/AidellyAi/Requests/Prompts/RunPromptRequest.cs` |
| `PromptsRunRequest` | `src/AidellyAi/Models/PromptsRunRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `RunPromptError` | `src/AidellyAi/Errors/RunPromptError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

