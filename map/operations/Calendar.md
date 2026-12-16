<!-- Generated file — do not edit; regenerated with the SDK. -->

# Calendar — operations

Accessor: `client.Calendar` · Source: `src/AidellyAi/Api/Calendar.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBulkFillJob

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateBulkFillJob(CreateBulkFillJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, CreateBulkFillJobError>> CreateBulkFillJobAsResult(CreateBulkFillJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateBulkFillJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBulkFillJobRequest` | `src/AidellyAi/Requests/Calendar/CreateBulkFillJobRequest.cs` |
| `CalendarBulkFillRequest` | `src/AidellyAi/Models/CalendarBulkFillRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `CreateBulkFillJobError` | `src/AidellyAi/Errors/CreateBulkFillJobError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteCalendarEvent

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteCalendarEvent(DeleteCalendarEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, DeleteCalendarEventError>> DeleteCalendarEventAsResult(DeleteCalendarEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCalendarEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCalendarEventRequest` | `src/AidellyAi/Requests/Calendar/DeleteCalendarEventRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `DeleteCalendarEventError` | `src/AidellyAi/Errors/DeleteCalendarEventError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteCalendarShareLink

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteCalendarShareLink(DeleteCalendarShareLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `CalendarShareLinksResponse`
- **Result**: `Task<ApiResult<CalendarShareLinksResponse, DeleteCalendarShareLinkError>> DeleteCalendarShareLinkAsResult(DeleteCalendarShareLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCalendarShareLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCalendarShareLinkRequest` | `src/AidellyAi/Requests/Calendar/DeleteCalendarShareLinkRequest.cs` |
| `CalendarShareLinksResponse` | `src/AidellyAi/Models/CalendarShareLinksResponse.cs` |
| `DeleteCalendarShareLinkError` | `src/AidellyAi/Errors/DeleteCalendarShareLinkError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetBulkFillJob

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetBulkFillJob(GetBulkFillJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetBulkFillJobError>> GetBulkFillJobAsResult(GetBulkFillJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBulkFillJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBulkFillJobRequest` | `src/AidellyAi/Requests/Calendar/GetBulkFillJobRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetBulkFillJobError` | `src/AidellyAi/Errors/GetBulkFillJobError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListCalendarEvents

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListCalendarEvents(ListCalendarEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListCalendarEventsError>> ListCalendarEventsAsResult(ListCalendarEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCalendarEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCalendarEventsRequest` | `src/AidellyAi/Requests/Calendar/ListCalendarEventsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListCalendarEventsError` | `src/AidellyAi/Errors/ListCalendarEventsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateCalendarEvent

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateCalendarEvent(UpdateCalendarEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, UpdateCalendarEventError>> UpdateCalendarEventAsResult(UpdateCalendarEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCalendarEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCalendarEventRequest` | `src/AidellyAi/Requests/Calendar/UpdateCalendarEventRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `UpdateCalendarEventError` | `src/AidellyAi/Errors/UpdateCalendarEventError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

