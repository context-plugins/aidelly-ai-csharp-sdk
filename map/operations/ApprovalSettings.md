<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApprovalSettings — operations

Accessor: `client.ApprovalSettings` · Source: `src/AidellyAi/Api/ApprovalSettings.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetApprovalSettings

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GetApprovalSettings(GetApprovalSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Returns**: `WorkspacesApprovalSettingsResponse`
- **Result**: `Task<ApiResult<WorkspacesApprovalSettingsResponse, RawError>> GetApprovalSettingsAsResult(GetApprovalSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetApprovalSettingsRequest` | `src/AidellyAi/Requests/ApprovalSettings/GetApprovalSettingsRequest.cs` |
| `WorkspacesApprovalSettingsResponse` | `src/AidellyAi/Models/WorkspacesApprovalSettingsResponse.cs` |

### UpdateApprovalSettings

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `UpdateApprovalSettings(UpdateApprovalSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `IdempotencyKey`, `Body`
- **Returns**: `WorkspacesApprovalSettingsResponseUpdateApprovalSettings`
- **Result**: `Task<ApiResult<WorkspacesApprovalSettingsResponseUpdateApprovalSettings, RawError>> UpdateApprovalSettingsAsResult(UpdateApprovalSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateApprovalSettingsRequest` | `src/AidellyAi/Requests/ApprovalSettings/UpdateApprovalSettingsRequest.cs` |
| `WorkspacesApprovalSettingsRequest` | `src/AidellyAi/Models/WorkspacesApprovalSettingsRequest.cs` |
| `WorkspacesApprovalSettingsResponseUpdateApprovalSettings` | `src/AidellyAi/Models/WorkspacesApprovalSettingsResponseUpdateApprovalSettings.cs` |

