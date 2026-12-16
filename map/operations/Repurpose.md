<!-- Generated file — do not edit; regenerated with the SDK. -->

# Repurpose — operations

Accessor: `client.Repurpose` · Source: `src/AidellyAi/Api/Repurpose.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRepurposeJob

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateRepurposeJob(CreateRepurposeJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `RepurposeJobEnvelope`
- **Result**: `Task<ApiResult<RepurposeJobEnvelope, CreateRepurposeJobError>> CreateRepurposeJobAsResult(CreateRepurposeJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRepurposeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 402, 403, 429, 500, 502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRepurposeJobOperationRequest` | `src/AidellyAi/Requests/Repurpose/CreateRepurposeJobOperationRequest.cs` |
| `CreateRepurposeJobRequest` | `src/AidellyAi/Models/CreateRepurposeJobRequest.cs` |
| `RepurposeJobEnvelope` | `src/AidellyAi/Models/RepurposeJobEnvelope.cs` |
| `CreateRepurposeJobError` | `src/AidellyAi/Errors/CreateRepurposeJobError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetRepurposeJob

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetRepurposeJob(GetRepurposeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RepurposeJobEnvelope`
- **Result**: `Task<ApiResult<RepurposeJobEnvelope, GetRepurposeJobError>> GetRepurposeJobAsResult(GetRepurposeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRepurposeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRepurposeJobRequest` | `src/AidellyAi/Requests/Repurpose/GetRepurposeJobRequest.cs` |
| `RepurposeJobEnvelope` | `src/AidellyAi/Models/RepurposeJobEnvelope.cs` |
| `GetRepurposeJobError` | `src/AidellyAi/Errors/GetRepurposeJobError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListRepurposeJobs

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListRepurposeJobs(ListRepurposeJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `RepurposeJobListEnvelope`
- **Result**: `Task<ApiResult<RepurposeJobListEnvelope, ListRepurposeJobsError>> ListRepurposeJobsAsResult(ListRepurposeJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRepurposeJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRepurposeJobsRequest` | `src/AidellyAi/Requests/Repurpose/ListRepurposeJobsRequest.cs` |
| `RepurposeJobListEnvelope` | `src/AidellyAi/Models/RepurposeJobListEnvelope.cs` |
| `ListRepurposeJobsError` | `src/AidellyAi/Errors/ListRepurposeJobsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

