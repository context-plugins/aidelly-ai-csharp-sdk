<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tasks — operations

Accessor: `client.Tasks` · Source: `src/AidellyAi/Api/Tasks.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTask

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateTask(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `TaskEnvelope`
- **Result**: `Task<ApiResult<TaskEnvelope, CreateTaskError>> CreateTaskAsResult(CreateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTaskRequest` | `src/AidellyAi/Requests/Tasks/CreateTaskRequest.cs` |
| `TasksRequest` | `src/AidellyAi/Models/TasksRequest.cs` |
| `TaskEnvelope` | `src/AidellyAi/Models/TaskEnvelope.cs` |
| `CreateTaskError` | `src/AidellyAi/Errors/CreateTaskError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteTask

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteTask(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `TasksResponse`
- **Result**: `Task<ApiResult<TasksResponse, DeleteTaskError>> DeleteTaskAsResult(DeleteTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskRequest` | `src/AidellyAi/Requests/Tasks/DeleteTaskRequest.cs` |
| `TasksResponse` | `src/AidellyAi/Models/TasksResponse.cs` |
| `DeleteTaskError` | `src/AidellyAi/Errors/DeleteTaskError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetTask

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TaskEnvelope`
- **Result**: `Task<ApiResult<TaskEnvelope, GetTaskError>> GetTaskAsResult(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskRequest` | `src/AidellyAi/Requests/Tasks/GetTaskRequest.cs` |
| `TaskEnvelope` | `src/AidellyAi/Models/TaskEnvelope.cs` |
| `GetTaskError` | `src/AidellyAi/Errors/GetTaskError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListTasks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListTasks(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `assignee` ← `Assignee`, `mine` ← `Mine`, `include_completed` ← `IncludeCompleted`, `limit` ← `Limit`, `offset` ← `Offset`, `cursor` ← `Cursor`
- **Returns**: `TaskListEnvelope`
- **Result**: `Task<ApiResult<TaskListEnvelope, ListTasksError>> ListTasksAsResult(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTasksRequest` | `src/AidellyAi/Requests/Tasks/ListTasksRequest.cs` |
| `TaskListEnvelope` | `src/AidellyAi/Models/TaskListEnvelope.cs` |
| `ListTasksError` | `src/AidellyAi/Errors/ListTasksError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateTask

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`, `Body`
- **Returns**: `TaskEnvelope`
- **Result**: `Task<ApiResult<TaskEnvelope, UpdateTaskError>> UpdateTaskAsResult(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskRequest` | `src/AidellyAi/Requests/Tasks/UpdateTaskRequest.cs` |
| `TasksRequestUpdateTask` | `src/AidellyAi/Models/TasksRequestUpdateTask.cs` |
| `TaskEnvelope` | `src/AidellyAi/Models/TaskEnvelope.cs` |
| `UpdateTaskError` | `src/AidellyAi/Errors/UpdateTaskError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

