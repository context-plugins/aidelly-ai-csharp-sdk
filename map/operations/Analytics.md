<!-- Generated file — do not edit; regenerated with the SDK. -->

# Analytics — operations

Accessor: `client.Analytics` · Source: `src/AidellyAi/Api/Analytics.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAnalyticsSummary

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetAnalyticsSummary(GetAnalyticsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `timeframe` ← `Timeframe`, `startDate` ← `StartDate`, `endDate` ← `EndDate`, `includeInsights` ← `IncludeInsights`, `includeActivity` ← `IncludeActivity`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetAnalyticsSummaryError>> GetAnalyticsSummaryAsResult(GetAnalyticsSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnalyticsSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnalyticsSummaryRequest` | `src/AidellyAi/Requests/Analytics/GetAnalyticsSummaryRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetAnalyticsSummaryError` | `src/AidellyAi/Errors/GetAnalyticsSummaryError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetAnalyticsUnified

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetAnalyticsUnified(GetAnalyticsUnifiedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `From`, `To`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `platforms` ← `Platforms`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, GetAnalyticsUnifiedError>> GetAnalyticsUnifiedAsResult(GetAnalyticsUnifiedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAnalyticsUnifiedError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnalyticsUnifiedRequest` | `src/AidellyAi/Requests/Analytics/GetAnalyticsUnifiedRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `GetAnalyticsUnifiedError` | `src/AidellyAi/Errors/GetAnalyticsUnifiedError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListAnalyticsInsights

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListAnalyticsInsights(ListAnalyticsInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `platforms` ← `Platforms`, `limit` ← `Limit`, `type` ← `Type`, `dismissed` ← `Dismissed`, `cursor` ← `Cursor`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListAnalyticsInsightsError>> ListAnalyticsInsightsAsResult(ListAnalyticsInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnalyticsInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalyticsInsightsRequest` | `src/AidellyAi/Requests/Analytics/ListAnalyticsInsightsRequest.cs` |
| `Dismissed` | `src/AidellyAi/Models/Enums/Dismissed.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListAnalyticsInsightsError` | `src/AidellyAi/Errors/ListAnalyticsInsightsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RegenerateAnalyticsInsights

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RegenerateAnalyticsInsights(RegenerateAnalyticsInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, RegenerateAnalyticsInsightsError>> RegenerateAnalyticsInsightsAsResult(RegenerateAnalyticsInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegenerateAnalyticsInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegenerateAnalyticsInsightsRequest` | `src/AidellyAi/Requests/Analytics/RegenerateAnalyticsInsightsRequest.cs` |
| `AnalyticsInsightsRequest` | `src/AidellyAi/Models/AnalyticsInsightsRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `RegenerateAnalyticsInsightsError` | `src/AidellyAi/Errors/RegenerateAnalyticsInsightsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateAnalyticsInsight

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateAnalyticsInsight(UpdateAnalyticsInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, UpdateAnalyticsInsightError>> UpdateAnalyticsInsightAsResult(UpdateAnalyticsInsightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAnalyticsInsightError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnalyticsInsightRequest` | `src/AidellyAi/Requests/Analytics/UpdateAnalyticsInsightRequest.cs` |
| `AnalyticsInsightsRequestUpdateAnalyticsInsight` | `src/AidellyAi/Models/AnalyticsInsightsRequestUpdateAnalyticsInsight.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `UpdateAnalyticsInsightError` | `src/AidellyAi/Errors/UpdateAnalyticsInsightError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

