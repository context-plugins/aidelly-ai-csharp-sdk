<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/AidellyAi/Api/WebhooksApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateWebhook(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `WebhookEnvelope`
- **Result**: `Task<ApiResult<WebhookEnvelope, CreateWebhookError>> CreateWebhookAsResult(CreateWebhookOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWebhookOperationRequest` | `src/AidellyAi/Requests/WebhooksApi/CreateWebhookOperationRequest.cs` |
| `CreateWebhookRequest` | `src/AidellyAi/Models/CreateWebhookRequest.cs` |
| `WebhookEnvelope` | `src/AidellyAi/Models/WebhookEnvelope.cs` |
| `CreateWebhookError` | `src/AidellyAi/Errors/CreateWebhookError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteWebhook

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, DeleteWebhookError>> DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/AidellyAi/Requests/WebhooksApi/DeleteWebhookRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `DeleteWebhookError` | `src/AidellyAi/Errors/DeleteWebhookError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListWebhookDeliveries

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWebhookDeliveries(ListWebhookDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `status` ← `Status`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `WebhooksDeliveriesResponse`
- **Result**: `Task<ApiResult<WebhooksDeliveriesResponse, ListWebhookDeliveriesError>> ListWebhookDeliveriesAsResult(ListWebhookDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWebhookDeliveriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhookDeliveriesRequest` | `src/AidellyAi/Requests/WebhooksApi/ListWebhookDeliveriesRequest.cs` |
| `StatusAidellyPublicWebhooksApi` | `src/AidellyAi/Models/Enums/StatusAidellyPublicWebhooksApi.cs` |
| `WebhooksDeliveriesResponse` | `src/AidellyAi/Models/WebhooksDeliveriesResponse.cs` |
| `ListWebhookDeliveriesError` | `src/AidellyAi/Errors/ListWebhookDeliveriesError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListWebhooks

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UsageEnvelope`
- **Result**: `Task<ApiResult<UsageEnvelope, ListWebhooksError>> ListWebhooksAsResult(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhooksRequest` | `src/AidellyAi/Requests/WebhooksApi/ListWebhooksRequest.cs` |
| `UsageEnvelope` | `src/AidellyAi/Models/UsageEnvelope.cs` |
| `ListWebhooksError` | `src/AidellyAi/Errors/ListWebhooksError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

