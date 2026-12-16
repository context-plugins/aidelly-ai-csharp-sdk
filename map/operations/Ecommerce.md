<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ecommerce — operations

Accessor: `client.Ecommerce` · Source: `src/AidellyAi/Api/Ecommerce.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConnectEcommerceStore

- **Auth**: `options.BearerAuth`
- **Signature**: `ConnectEcommerceStore(ConnectEcommerceStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `EcommerceStoresResponseWithDataAsEcommerceStore`
- **Result**: `Task<ApiResult<EcommerceStoresResponseWithDataAsEcommerceStore, ConnectEcommerceStoreError>> ConnectEcommerceStoreAsResult(ConnectEcommerceStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ConnectEcommerceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConnectEcommerceStoreOperationRequest` | `src/AidellyAi/Requests/Ecommerce/ConnectEcommerceStoreOperationRequest.cs` |
| `ConnectEcommerceStoreRequest` | `src/AidellyAi/Models/ConnectEcommerceStoreRequest.cs` |
| `EcommerceStoresResponseWithDataAsEcommerceStore` | `src/AidellyAi/Models/EcommerceStoresResponseWithDataAsEcommerceStore.cs` |
| `ConnectEcommerceStoreError` | `src/AidellyAi/Errors/ConnectEcommerceStoreError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DisconnectEcommerceStore

- **Auth**: `options.BearerAuth`
- **Signature**: `DisconnectEcommerceStore(DisconnectEcommerceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `EcommerceStoresResponseDisconnectEcommerceStore`
- **Result**: `Task<ApiResult<EcommerceStoresResponseDisconnectEcommerceStore, DisconnectEcommerceStoreError>> DisconnectEcommerceStoreAsResult(DisconnectEcommerceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisconnectEcommerceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectEcommerceStoreRequest` | `src/AidellyAi/Requests/Ecommerce/DisconnectEcommerceStoreRequest.cs` |
| `EcommerceStoresResponseDisconnectEcommerceStore` | `src/AidellyAi/Models/EcommerceStoresResponseDisconnectEcommerceStore.cs` |
| `DisconnectEcommerceStoreError` | `src/AidellyAi/Errors/DisconnectEcommerceStoreError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetEcommerceStore

- **Auth**: `options.BearerAuth`
- **Signature**: `GetEcommerceStore(GetEcommerceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EcommerceStoresResponseWithDataAsEcommerceStore`
- **Result**: `Task<ApiResult<EcommerceStoresResponseWithDataAsEcommerceStore, GetEcommerceStoreError>> GetEcommerceStoreAsResult(GetEcommerceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEcommerceStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEcommerceStoreRequest` | `src/AidellyAi/Requests/Ecommerce/GetEcommerceStoreRequest.cs` |
| `EcommerceStoresResponseWithDataAsEcommerceStore` | `src/AidellyAi/Models/EcommerceStoresResponseWithDataAsEcommerceStore.cs` |
| `GetEcommerceStoreError` | `src/AidellyAi/Errors/GetEcommerceStoreError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListEcommerceProducts

- **Auth**: `options.BearerAuth`
- **Signature**: `ListEcommerceProducts(ListEcommerceProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `store_id` ← `StoreId`, `q` ← `Q`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `EcommerceProductsResponse`
- **Result**: `Task<ApiResult<EcommerceProductsResponse, RawError>> ListEcommerceProductsAsResult(ListEcommerceProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListEcommerceProductsRequest` | `src/AidellyAi/Requests/Ecommerce/ListEcommerceProductsRequest.cs` |
| `EcommerceProductsResponse` | `src/AidellyAi/Models/EcommerceProductsResponse.cs` |

### ListEcommerceStores

- **Auth**: `options.BearerAuth`
- **Signature**: `ListEcommerceStores(ListEcommerceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EcommerceStoresResponse`
- **Result**: `Task<ApiResult<EcommerceStoresResponse, ListEcommerceStoresError>> ListEcommerceStoresAsResult(ListEcommerceStoresRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEcommerceStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEcommerceStoresRequest` | `src/AidellyAi/Requests/Ecommerce/ListEcommerceStoresRequest.cs` |
| `EcommerceStoresResponse` | `src/AidellyAi/Models/EcommerceStoresResponse.cs` |
| `ListEcommerceStoresError` | `src/AidellyAi/Errors/ListEcommerceStoresError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### SyncEcommerceStore

- **Auth**: `options.BearerAuth`
- **Signature**: `SyncEcommerceStore(SyncEcommerceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `EcommerceStoresSyncResponse`
- **Result**: `Task<ApiResult<EcommerceStoresSyncResponse, RawError>> SyncEcommerceStoreAsResult(SyncEcommerceStoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SyncEcommerceStoreRequest` | `src/AidellyAi/Requests/Ecommerce/SyncEcommerceStoreRequest.cs` |
| `EcommerceStoresSyncResponse` | `src/AidellyAi/Models/EcommerceStoresSyncResponse.cs` |

