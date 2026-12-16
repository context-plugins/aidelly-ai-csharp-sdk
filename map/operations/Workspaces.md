<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workspaces — operations

Accessor: `client.Workspaces` · Source: `src/AidellyAi/Api/Workspaces.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkspace

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`, `Body`
- **Returns**: `WorkspacesResponse`
- **Result**: `Task<ApiResult<WorkspacesResponse, CreateWorkspaceError>> CreateWorkspaceAsResult(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkspaceRequest` | `src/AidellyAi/Requests/Workspaces/CreateWorkspaceRequest.cs` |
| `WorkspacesRequest` | `src/AidellyAi/Models/WorkspacesRequest.cs` |
| `WorkspacesResponse` | `src/AidellyAi/Models/WorkspacesResponse.cs` |
| `CreateWorkspaceError` | `src/AidellyAi/Errors/CreateWorkspaceError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### DeleteWorkspace

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `ConfirmName`, `IdempotencyKey`
- **Query params (wire ← C#)**: `confirm_name` ← `ConfirmName`, `reason` ← `Reason`
- **Returns**: `WorkspacesResponseDeleteWorkspace`
- **Result**: `Task<ApiResult<WorkspacesResponseDeleteWorkspace, DeleteWorkspaceError>> DeleteWorkspaceAsResult(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkspaceRequest` | `src/AidellyAi/Requests/Workspaces/DeleteWorkspaceRequest.cs` |
| `WorkspacesResponseDeleteWorkspace` | `src/AidellyAi/Models/WorkspacesResponseDeleteWorkspace.cs` |
| `DeleteWorkspaceError` | `src/AidellyAi/Errors/DeleteWorkspaceError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetAgencyOverview

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetAgencyOverview(GetAgencyOverviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `tz` ← `Tz`
- **Returns**: `AgencyOverviewResponse`
- **Result**: `Task<ApiResult<AgencyOverviewResponse, GetAgencyOverviewError>> GetAgencyOverviewAsResult(GetAgencyOverviewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAgencyOverviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgencyOverviewRequest` | `src/AidellyAi/Requests/Workspaces/GetAgencyOverviewRequest.cs` |
| `AgencyOverviewResponse` | `src/AidellyAi/Models/AgencyOverviewResponse.cs` |
| `GetAgencyOverviewError` | `src/AidellyAi/Errors/GetAgencyOverviewError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### GetWorkspace

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetWorkspace(GetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `WorkspacesResponseGetWorkspace`
- **Result**: `Task<ApiResult<WorkspacesResponseGetWorkspace, GetWorkspaceError>> GetWorkspaceAsResult(GetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkspaceRequest` | `src/AidellyAi/Requests/Workspaces/GetWorkspaceRequest.cs` |
| `WorkspacesResponseGetWorkspace` | `src/AidellyAi/Models/WorkspacesResponseGetWorkspace.cs` |
| `GetWorkspaceError` | `src/AidellyAi/Errors/GetWorkspaceError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### InviteWorkspaceMember

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `InviteWorkspaceMember(InviteWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `IdempotencyKey`, `Body`
- **Returns**: `WorkspacesInvitationsResponse`
- **Result**: `Task<ApiResult<WorkspacesInvitationsResponse, InviteWorkspaceMemberError>> InviteWorkspaceMemberAsResult(InviteWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InviteWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InviteWorkspaceMemberRequest` | `src/AidellyAi/Requests/Workspaces/InviteWorkspaceMemberRequest.cs` |
| `WorkspacesInvitationsRequest` | `src/AidellyAi/Models/WorkspacesInvitationsRequest.cs` |
| `WorkspacesInvitationsResponse` | `src/AidellyAi/Models/WorkspacesInvitationsResponse.cs` |
| `InviteWorkspaceMemberError` | `src/AidellyAi/Errors/InviteWorkspaceMemberError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListWorkspaceMembers

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWorkspaceMembers(ListWorkspaceMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `WorkspacesMembersResponse`
- **Result**: `Task<ApiResult<WorkspacesMembersResponse, ListWorkspaceMembersError>> ListWorkspaceMembersAsResult(ListWorkspaceMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkspaceMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkspaceMembersRequest` | `src/AidellyAi/Requests/Workspaces/ListWorkspaceMembersRequest.cs` |
| `WorkspacesMembersResponse` | `src/AidellyAi/Models/WorkspacesMembersResponse.cs` |
| `ListWorkspaceMembersError` | `src/AidellyAi/Errors/ListWorkspaceMembersError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### ListWorkspaces

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListWorkspaces(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `WorkspacesEnvelope`
- **Result**: `Task<ApiResult<WorkspacesEnvelope, ListWorkspacesError>> ListWorkspacesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WorkspacesEnvelope` | `src/AidellyAi/Models/WorkspacesEnvelope.cs` |
| `ListWorkspacesError` | `src/AidellyAi/Errors/ListWorkspacesError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RemoveWorkspaceMember

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RemoveWorkspaceMember(RemoveWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `UserId`, `IdempotencyKey`
- **Query params (wire ← C#)**: `user_id` ← `UserId`
- **Returns**: `WorkspacesMembersResponseRemoveWorkspaceMember`
- **Result**: `Task<ApiResult<WorkspacesMembersResponseRemoveWorkspaceMember, RemoveWorkspaceMemberError>> RemoveWorkspaceMemberAsResult(RemoveWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveWorkspaceMemberRequest` | `src/AidellyAi/Requests/Workspaces/RemoveWorkspaceMemberRequest.cs` |
| `WorkspacesMembersResponseRemoveWorkspaceMember` | `src/AidellyAi/Models/WorkspacesMembersResponseRemoveWorkspaceMember.cs` |
| `RemoveWorkspaceMemberError` | `src/AidellyAi/Errors/RemoveWorkspaceMemberError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### RevokeWorkspaceInvitation

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `RevokeWorkspaceInvitation(RevokeWorkspaceInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `IdempotencyKey`, `Body`
- **Returns**: `WorkspacesInvitationsResponseRevokeWorkspaceInvitation`
- **Result**: `Task<ApiResult<WorkspacesInvitationsResponseRevokeWorkspaceInvitation, RevokeWorkspaceInvitationError>> RevokeWorkspaceInvitationAsResult(RevokeWorkspaceInvitationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeWorkspaceInvitationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeWorkspaceInvitationRequest` | `src/AidellyAi/Requests/Workspaces/RevokeWorkspaceInvitationRequest.cs` |
| `WorkspacesInvitationsRequestRevokeWorkspaceInvitation` | `src/AidellyAi/Models/WorkspacesInvitationsRequestRevokeWorkspaceInvitation.cs` |
| `WorkspacesInvitationsResponseRevokeWorkspaceInvitation` | `src/AidellyAi/Models/WorkspacesInvitationsResponseRevokeWorkspaceInvitation.cs` |
| `RevokeWorkspaceInvitationError` | `src/AidellyAi/Errors/RevokeWorkspaceInvitationError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateWorkspace

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateWorkspace(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `IdempotencyKey`, `Body`
- **Returns**: `WorkspacesResponseUpdateWorkspace`
- **Result**: `Task<ApiResult<WorkspacesResponseUpdateWorkspace, UpdateWorkspaceError>> UpdateWorkspaceAsResult(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceRequest` | `src/AidellyAi/Requests/Workspaces/UpdateWorkspaceRequest.cs` |
| `WorkspacesRequestUpdateWorkspace` | `src/AidellyAi/Models/WorkspacesRequestUpdateWorkspace.cs` |
| `WorkspacesResponseUpdateWorkspace` | `src/AidellyAi/Models/WorkspacesResponseUpdateWorkspace.cs` |
| `UpdateWorkspaceError` | `src/AidellyAi/Errors/UpdateWorkspaceError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

### UpdateWorkspaceMember

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateWorkspaceMember(UpdateWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `IdempotencyKey`, `Body`
- **Returns**: `WorkspacesMembersResponseUpdateWorkspaceMember`
- **Result**: `Task<ApiResult<WorkspacesMembersResponseUpdateWorkspaceMember, UpdateWorkspaceMemberError>> UpdateWorkspaceMemberAsResult(UpdateWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceMemberRequest` | `src/AidellyAi/Requests/Workspaces/UpdateWorkspaceMemberRequest.cs` |
| `WorkspacesMembersRequest` | `src/AidellyAi/Models/WorkspacesMembersRequest.cs` |
| `WorkspacesMembersResponseUpdateWorkspaceMember` | `src/AidellyAi/Models/WorkspacesMembersResponseUpdateWorkspaceMember.cs` |
| `UpdateWorkspaceMemberError` | `src/AidellyAi/Errors/UpdateWorkspaceMemberError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

