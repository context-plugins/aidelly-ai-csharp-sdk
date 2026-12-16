<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accounts — operations

Accessor: `client.Accounts` · Source: `src/AidellyAi/Api/Accounts.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAccounts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListAccounts(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAidellyWorkspaceId`
- **Returns**: `AccountsEnvelope`
- **Result**: `Task<ApiResult<AccountsEnvelope, ListAccountsError>> ListAccountsAsResult(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsRequest` | `src/AidellyAi/Requests/Accounts/ListAccountsRequest.cs` |
| `AccountsEnvelope` | `src/AidellyAi/Models/AccountsEnvelope.cs` |
| `ListAccountsError` | `src/AidellyAi/Errors/ListAccountsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListConnectionAttempts

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListConnectionAttempts(ListConnectionAttemptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAidellyWorkspaceId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `outcome` ← `Outcome`, `cursor` ← `Cursor`
- **Returns**: `ConnectionAttemptsResponse`
- **Result**: `Task<ApiResult<ConnectionAttemptsResponse, ListConnectionAttemptsError>> ListConnectionAttemptsAsResult(ListConnectionAttemptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectionAttemptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectionAttemptsRequest` | `src/AidellyAi/Requests/Accounts/ListConnectionAttemptsRequest.cs` |
| `Outcome` | `src/AidellyAi/Models/Enums/Outcome.cs` |
| `ConnectionAttemptsResponse` | `src/AidellyAi/Models/ConnectionAttemptsResponse.cs` |
| `ListConnectionAttemptsError` | `src/AidellyAi/Errors/ListConnectionAttemptsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListPinterestBoards

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPinterestBoards(ListPinterestBoardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAidellyWorkspaceId`
- **Query params (wire ← C#)**: `page_size` ← `PageSize`, `bookmark` ← `Bookmark`
- **Returns**: `AccountsPinterestBoardsResponse`
- **Result**: `Task<ApiResult<AccountsPinterestBoardsResponse, ListPinterestBoardsError>> ListPinterestBoardsAsResult(ListPinterestBoardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPinterestBoardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPinterestBoardsRequest` | `src/AidellyAi/Requests/Accounts/ListPinterestBoardsRequest.cs` |
| `AccountsPinterestBoardsResponse` | `src/AidellyAi/Models/AccountsPinterestBoardsResponse.cs` |
| `ListPinterestBoardsError` | `src/AidellyAi/Errors/ListPinterestBoardsError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

