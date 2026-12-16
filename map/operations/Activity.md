<!-- Generated file — do not edit; regenerated with the SDK. -->

# Activity — operations

Accessor: `client.Activity` · Source: `src/AidellyAi/Api/Activity.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListActivity

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `ListActivity(ListActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `action` ← `Action`, `actor_type` ← `ActorType`, `since` ← `Since`, `until` ← `Until`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ActivityListEnvelope`
- **Result**: `Task<ApiResult<ActivityListEnvelope, ListActivityError>> ListActivityAsResult(ListActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActivityRequest` | `src/AidellyAi/Requests/Activity/ListActivityRequest.cs` |
| `ActorTypeListActivity` | `src/AidellyAi/Models/Enums/ActorTypeListActivity.cs` |
| `ActivityListEnvelope` | `src/AidellyAi/Models/ActivityListEnvelope.cs` |
| `ListActivityError` | `src/AidellyAi/Errors/ListActivityError.cs` |
| `ErrorEnvelope` | `src/AidellyAi/Models/ErrorEnvelope.cs` |

