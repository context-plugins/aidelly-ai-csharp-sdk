<!-- Generated file — do not edit; regenerated with the SDK. -->

# Usage — operations

Accessor: `client.Usage` · Source: `src/AidellyAi/Api/Usage.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAiCreditBalance

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetAiCreditBalance(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AiCreditBalanceEnvelope`
- **Result**: `Task<ApiResult<AiCreditBalanceEnvelope, GetAiCreditBalanceError>> GetAiCreditBalanceAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAiCreditBalanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AiCreditBalanceEnvelope` | `src/AidellyAi/Models/AiCreditBalanceEnvelope.cs` |
| `GetAiCreditBalanceError` | `src/AidellyAi/Errors/GetAiCreditBalanceError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetUsage

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetUsage(GetUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetUsageError>> GetUsageAsResult(GetUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUsageRequest` | `src/AidellyAi/Requests/Usage/GetUsageRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetUsageError` | `src/AidellyAi/Errors/GetUsageError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

