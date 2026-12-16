<!-- Generated file — do not edit; regenerated with the SDK. -->

# Inbox — operations

Accessor: `client.Inbox` · Source: `src/AidellyAi/Api/Inbox.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInboxAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateInboxAutomation(CreateInboxAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, CreateInboxAutomationError>> CreateInboxAutomationAsResult(CreateInboxAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInboxAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInboxAutomationRequest` | `src/AidellyAi/Requests/Inbox/CreateInboxAutomationRequest.cs` |
| `InboxAutomationsRequest` | `src/AidellyAi/Models/InboxAutomationsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `CreateInboxAutomationError` | `src/AidellyAi/Errors/CreateInboxAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteInboxAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteInboxAutomation(DeleteInboxAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, DeleteInboxAutomationError>> DeleteInboxAutomationAsResult(DeleteInboxAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInboxAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInboxAutomationRequest` | `src/AidellyAi/Requests/Inbox/DeleteInboxAutomationRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `DeleteInboxAutomationError` | `src/AidellyAi/Errors/DeleteInboxAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DraftInboxReply

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DraftInboxReply(DraftInboxReplyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, DraftInboxReplyError>> DraftInboxReplyAsResult(DraftInboxReplyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DraftInboxReplyError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DraftInboxReplyRequest` | `src/AidellyAi/Requests/Inbox/DraftInboxReplyRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `DraftInboxReplyError` | `src/AidellyAi/Errors/DraftInboxReplyError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetInboxLead

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetInboxLead(GetInboxLeadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetInboxLeadError>> GetInboxLeadAsResult(GetInboxLeadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInboxLeadError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInboxLeadRequest` | `src/AidellyAi/Requests/Inbox/GetInboxLeadRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetInboxLeadError` | `src/AidellyAi/Errors/GetInboxLeadError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListInboxAutomations

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListInboxAutomations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListInboxAutomationsError>> ListInboxAutomationsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInboxAutomationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListInboxAutomationsError` | `src/AidellyAi/Errors/ListInboxAutomationsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListInboxItems

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListInboxItems(ListInboxItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListInboxItemsError>> ListInboxItemsAsResult(ListInboxItemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInboxItemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInboxItemsRequest` | `src/AidellyAi/Requests/Inbox/ListInboxItemsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListInboxItemsError` | `src/AidellyAi/Errors/ListInboxItemsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListInboxLeads

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListInboxLeads(ListInboxLeadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `stage` ← `Stage`, `since` ← `Since`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListInboxLeadsError>> ListInboxLeadsAsResult(ListInboxLeadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInboxLeadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInboxLeadsRequest` | `src/AidellyAi/Requests/Inbox/ListInboxLeadsRequest.cs` |
| `Stage` | `src/AidellyAi/Models/Enums/Stage.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListInboxLeadsError` | `src/AidellyAi/Errors/ListInboxLeadsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RespondInboxItem

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RespondInboxItem(RespondInboxItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, RespondInboxItemError>> RespondInboxItemAsResult(RespondInboxItemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RespondInboxItemError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RespondInboxItemRequest` | `src/AidellyAi/Requests/Inbox/RespondInboxItemRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `RespondInboxItemError` | `src/AidellyAi/Errors/RespondInboxItemError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateInboxAutomation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateInboxAutomation(UpdateInboxAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, UpdateInboxAutomationError>> UpdateInboxAutomationAsResult(UpdateInboxAutomationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateInboxAutomationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInboxAutomationRequest` | `src/AidellyAi/Requests/Inbox/UpdateInboxAutomationRequest.cs` |
| `InboxAutomationsRequestUpdateInboxAutomation` | `src/AidellyAi/Models/InboxAutomationsRequestUpdateInboxAutomation.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `UpdateInboxAutomationError` | `src/AidellyAi/Errors/UpdateInboxAutomationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

