<!-- Generated file — do not edit; regenerated with the SDK. -->

# Automations — operations

Accessor: `client.Automations` · Source: `src/AidellyAi/Api/Automations.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateContentAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateContentAutomation(CreateContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, CreateContentAutomationError>> CreateContentAutomationAsResult(CreateContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateContentAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateContentAutomationRequest` | `src/AidellyAi/Requests/Automations/CreateContentAutomationRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `CreateContentAutomationError` | `src/AidellyAi/Errors/CreateContentAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteContentAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteContentAutomation(DeleteContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, DeleteContentAutomationError>> DeleteContentAutomationAsResult(DeleteContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteContentAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContentAutomationRequest` | `src/AidellyAi/Requests/Automations/DeleteContentAutomationRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `DeleteContentAutomationError` | `src/AidellyAi/Errors/DeleteContentAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetContentAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetContentAutomation(GetContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetContentAutomationError>> GetContentAutomationAsResult(GetContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetContentAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContentAutomationRequest` | `src/AidellyAi/Requests/Automations/GetContentAutomationRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetContentAutomationError` | `src/AidellyAi/Errors/GetContentAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListContentAutomations

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListContentAutomations(ListContentAutomationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListContentAutomationsError>> ListContentAutomationsAsResult(ListContentAutomationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContentAutomationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContentAutomationsRequest` | `src/AidellyAi/Requests/Automations/ListContentAutomationsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListContentAutomationsError` | `src/AidellyAi/Errors/ListContentAutomationsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### TriggerContentAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `TriggerContentAutomation(TriggerContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, TriggerContentAutomationError>> TriggerContentAutomationAsResult(TriggerContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TriggerContentAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TriggerContentAutomationRequest` | `src/AidellyAi/Requests/Automations/TriggerContentAutomationRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `TriggerContentAutomationError` | `src/AidellyAi/Errors/TriggerContentAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateContentAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateContentAutomation(UpdateContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, UpdateContentAutomationError>> UpdateContentAutomationAsResult(UpdateContentAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContentAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContentAutomationRequest` | `src/AidellyAi/Requests/Automations/UpdateContentAutomationRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `UpdateContentAutomationError` | `src/AidellyAi/Errors/UpdateContentAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

