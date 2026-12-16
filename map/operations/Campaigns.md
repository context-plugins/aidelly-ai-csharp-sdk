<!-- Generated file — do not edit; regenerated with the SDK. -->

# Campaigns — operations

Accessor: `client.Campaigns` · Source: `src/AidellyAi/Api/Campaigns.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCampaign

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `DeleteCampaign(DeleteCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `IdempotencyKey`
- **Returns**: `CampaignsResponse`
- **Result**: `Task<ApiResult<CampaignsResponse, DeleteCampaignError>> DeleteCampaignAsResult(DeleteCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCampaignError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCampaignRequest` | `src/AidellyAi/Requests/Campaigns/DeleteCampaignRequest.cs` |
| `CampaignsResponse` | `src/AidellyAi/Models/CampaignsResponse.cs` |
| `DeleteCampaignError` | `src/AidellyAi/Errors/DeleteCampaignError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

