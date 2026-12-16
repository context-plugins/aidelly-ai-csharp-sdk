<!-- Generated file — do not edit; regenerated with the SDK. -->

# Reports — operations

Accessor: `client.Reports` · Source: `src/AidellyAi/Api/Reports.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReport

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateReport(CreateReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `ReportsResponseWithDataAsDataReportsResponse`
- **Result**: `Task<ApiResult<ReportsResponseWithDataAsDataReportsResponse, CreateReportError>> CreateReportAsResult(CreateReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReportRequest` | `src/AidellyAi/Requests/Reports/CreateReportRequest.cs` |
| `ReportsRequest` | `src/AidellyAi/Models/ReportsRequest.cs` |
| `ReportsResponseWithDataAsDataReportsResponse` | `src/AidellyAi/Models/ReportsResponseWithDataAsDataReportsResponse.cs` |
| `CreateReportError` | `src/AidellyAi/Errors/CreateReportError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### CreateReportSchedule

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateReportSchedule(CreateReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `ReportsSchedulesResponseCreateReportSchedule`
- **Result**: `Task<ApiResult<ReportsSchedulesResponseCreateReportSchedule, CreateReportScheduleError>> CreateReportScheduleAsResult(CreateReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReportScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReportScheduleRequest` | `src/AidellyAi/Requests/Reports/CreateReportScheduleRequest.cs` |
| `ReportsSchedulesRequest` | `src/AidellyAi/Models/ReportsSchedulesRequest.cs` |
| `ReportsSchedulesResponseCreateReportSchedule` | `src/AidellyAi/Models/ReportsSchedulesResponseCreateReportSchedule.cs` |
| `CreateReportScheduleError` | `src/AidellyAi/Errors/CreateReportScheduleError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteReportSchedule

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteReportSchedule(DeleteReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `ReportsSchedulesResponseDeleteReportSchedule`
- **Result**: `Task<ApiResult<ReportsSchedulesResponseDeleteReportSchedule, DeleteReportScheduleError>> DeleteReportScheduleAsResult(DeleteReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReportScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReportScheduleRequest` | `src/AidellyAi/Requests/Reports/DeleteReportScheduleRequest.cs` |
| `ReportsSchedulesResponseDeleteReportSchedule` | `src/AidellyAi/Models/ReportsSchedulesResponseDeleteReportSchedule.cs` |
| `DeleteReportScheduleError` | `src/AidellyAi/Errors/DeleteReportScheduleError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetReport

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetReport(GetReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ReportsResponseWithDataAsDataReportsResponse`
- **Result**: `Task<ApiResult<ReportsResponseWithDataAsDataReportsResponse, GetReportError>> GetReportAsResult(GetReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReportRequest` | `src/AidellyAi/Requests/Reports/GetReportRequest.cs` |
| `ReportsResponseWithDataAsDataReportsResponse` | `src/AidellyAi/Models/ReportsResponseWithDataAsDataReportsResponse.cs` |
| `GetReportError` | `src/AidellyAi/Errors/GetReportError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetReportSchedule

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetReportSchedule(GetReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ReportsSchedulesResponseGetReportSchedule`
- **Result**: `Task<ApiResult<ReportsSchedulesResponseGetReportSchedule, GetReportScheduleError>> GetReportScheduleAsResult(GetReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReportScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReportScheduleRequest` | `src/AidellyAi/Requests/Reports/GetReportScheduleRequest.cs` |
| `ReportsSchedulesResponseGetReportSchedule` | `src/AidellyAi/Models/ReportsSchedulesResponseGetReportSchedule.cs` |
| `GetReportScheduleError` | `src/AidellyAi/Errors/GetReportScheduleError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListReportSchedules

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListReportSchedules(ListReportSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `active` ← `Active`, `cursor` ← `Cursor`
- **Returns**: `ReportsSchedulesResponse`
- **Result**: `Task<ApiResult<ReportsSchedulesResponse, ListReportSchedulesError>> ListReportSchedulesAsResult(ListReportSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReportSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReportSchedulesRequest` | `src/AidellyAi/Requests/Reports/ListReportSchedulesRequest.cs` |
| `ReportsSchedulesResponse` | `src/AidellyAi/Models/ReportsSchedulesResponse.cs` |
| `ListReportSchedulesError` | `src/AidellyAi/Errors/ListReportSchedulesError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListReports

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListReports(ListReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `ReportsResponse`
- **Result**: `Task<ApiResult<ReportsResponse, ListReportsError>> ListReportsAsResult(ListReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReportsRequest` | `src/AidellyAi/Requests/Reports/ListReportsRequest.cs` |
| `ReportsResponse` | `src/AidellyAi/Models/ReportsResponse.cs` |
| `ListReportsError` | `src/AidellyAi/Errors/ListReportsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateReportSchedule

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateReportSchedule(UpdateReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `ReportsSchedulesResponseUpdateReportSchedule`
- **Result**: `Task<ApiResult<ReportsSchedulesResponseUpdateReportSchedule, UpdateReportScheduleError>> UpdateReportScheduleAsResult(UpdateReportScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateReportScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateReportScheduleRequest` | `src/AidellyAi/Requests/Reports/UpdateReportScheduleRequest.cs` |
| `ReportsSchedulesRequestUpdateReportSchedule` | `src/AidellyAi/Models/ReportsSchedulesRequestUpdateReportSchedule.cs` |
| `ReportsSchedulesResponseUpdateReportSchedule` | `src/AidellyAi/Models/ReportsSchedulesResponseUpdateReportSchedule.cs` |
| `UpdateReportScheduleError` | `src/AidellyAi/Errors/UpdateReportScheduleError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

