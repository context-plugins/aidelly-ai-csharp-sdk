<!-- Generated file — do not edit; regenerated with the SDK. -->

# PostApprovals — operations

Accessor: `client.PostApprovals` · Source: `src/AidellyAi/Api/PostApprovals.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActionPostApproval

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ActionPostApproval(ActionPostApprovalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `PostsApprovalsResponseActionPostApproval`
- **Result**: `Task<ApiResult<PostsApprovalsResponseActionPostApproval, RawError>> ActionPostApprovalAsResult(ActionPostApprovalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ActionPostApprovalRequest` | `src/AidellyAi/Requests/PostApprovals/ActionPostApprovalRequest.cs` |
| `PostApprovalActionRequest` | `src/AidellyAi/Models/PostApprovalActionRequest.cs` |
| `PostsApprovalsResponseActionPostApproval` | `src/AidellyAi/Models/PostsApprovalsResponseActionPostApproval.cs` |

### ListPendingApprovals

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPendingApprovals(ListPendingApprovalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PostsApprovalsResponse`
- **Result**: `Task<ApiResult<PostsApprovalsResponse, RawError>> ListPendingApprovalsAsResult(ListPendingApprovalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPendingApprovalsRequest` | `src/AidellyAi/Requests/PostApprovals/ListPendingApprovalsRequest.cs` |
| `PostsApprovalsResponse` | `src/AidellyAi/Models/PostsApprovalsResponse.cs` |

### ListPostApprovalEvents

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListPostApprovalEvents(ListPostApprovalEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PostsApprovalsEventsResponse`
- **Result**: `Task<ApiResult<PostsApprovalsEventsResponse, RawError>> ListPostApprovalEventsAsResult(ListPostApprovalEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListPostApprovalEventsRequest` | `src/AidellyAi/Requests/PostApprovals/ListPostApprovalEventsRequest.cs` |
| `PostsApprovalsEventsResponse` | `src/AidellyAi/Models/PostsApprovalsEventsResponse.cs` |

