<!-- Generated file — do not edit; regenerated with the SDK. -->

# BrandInterview — operations

Accessor: `client.BrandInterview` · Source: `src/AidellyAi/Api/BrandInterview.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GenerateBrandInterviewQuestions

- **Auth**: `options.BearerAuth` OR `options.Oauth2`
- **Signature**: `GenerateBrandInterviewQuestions(GenerateBrandInterviewQuestionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdempotencyKey`
- **Returns**: `IdeasInterviewQuestionsResponse`
- **Result**: `Task<ApiResult<IdeasInterviewQuestionsResponse, RawError>> GenerateBrandInterviewQuestionsAsResult(GenerateBrandInterviewQuestionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GenerateBrandInterviewQuestionsRequest` | `src/AidellyAi/Requests/BrandInterview/GenerateBrandInterviewQuestionsRequest.cs` |
| `IdeasInterviewQuestionsRequest` | `src/AidellyAi/Models/IdeasInterviewQuestionsRequest.cs` |
| `IdeasInterviewQuestionsResponse` | `src/AidellyAi/Models/IdeasInterviewQuestionsResponse.cs` |

