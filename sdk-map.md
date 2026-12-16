<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — Aidelly Ai (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | Aidelly Ai |
| Root namespace | `AidellyAi` |
| Target frameworks | `net10.0`, `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `1.1.0` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/AidellyAi/AidellyAi.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
// TODO: configure more client options here
var options = new AidellyAiClientOptions
{
    BearerAuth = "YOUR_BEARER_TOKEN",
    Oauth2 = new OAuth2AuthorizationCodeCredentials
    {
        ClientId = "YOUR_CLIENT_ID",
        RedirectUri = "YOUR_REDIRECT_URI",
        PromptForAuthorizationCode = (authUrl, ct) => Task.FromResult(""),
    },
    Environment = ServerEnvironment.Production,
};
var client = new AidellyAiClient(httpClient, options);
```

DI alternative (`services.AddAidellyAiClient`):

```csharp
services.AddAidellyAiClient(options =>
{
    options.BearerAuth = "YOUR_BEARER_TOKEN";
    options.Oauth2 =
        new OAuth2AuthorizationCodeCredentials
        {
            ClientId = "YOUR_CLIENT_ID",
            RedirectUri = "YOUR_REDIRECT_URI",
            PromptForAuthorizationCode = (authUrl, ct) => Task.FromResult(""),
        };
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.Accounts`). Source: `src/AidellyAi/AidellyAiClient.cs`. The only constructor is `AidellyAiClient(HttpClient httpClient, AidellyAiClientOptions options)`.

All `AidellyAiClientOptions` properties (source: `src/AidellyAi/AidellyAiClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `Timeout` | `TimeSpan` |
| `StreamReadTimeout` | `TimeSpan` |
| `Hooks` | `IReadOnlyList<SdkHook>` |
| `BearerAuth` | `string?` |
| `BearerAuthProvider` | `CredentialProvider<string>?` |
| `Oauth2` | `OAuth2AuthorizationCodeCredentials?` |

`ServerEnvironment` (source: `src/AidellyAi/Servers/ServerEnvironment.cs`, namespace `AidellyAi.Servers`)
`OAuth2AuthorizationCodeCredentials` (source: `src/AidellyAi/Core/Authentication/OAuth2/AuthorizationCode/OAuth2AuthorizationCodeCredentials.cs`, namespace `AidellyAi.Core.Authentication.OAuth2.AuthorizationCode`)

`RetryOptions` members (namespace `AidellyAi.Core.Configuration` — add `using AidellyAi.Core.Configuration;`; source: `src/AidellyAi/Core/Configuration/RetryOptions.cs`; every member has a default, so set only what you change, and `RetryOptions.Disabled()` turns retries off):

| Member | Type | Default |
| --- | --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` | 408, 425, 429, 500, 502, 503, 504 |
| `IdempotentMethods` | `IReadOnlyList<HttpMethod>` | `GET`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| `MaxRetries` | `int` | 3 |
| `Delay` | `TimeSpan` | 1 s |
| `BackoffFactor` | `double` | 2 |
| `MaxJitter` | `TimeSpan` | 500 ms |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/AidellyAi/Core/Exceptions/ApiException.cs`, namespace `AidellyAi.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `AidellyAi.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError([NotNullWhen(true)] out RawError? error)` fallback, and an exhaustive `Match` pair — `Match<TResult>(Func<T, TResult> on{Arm}…, Func<RawError, TResult> otherwise)` and its `Action` twin — with one `on…` arm per accessor, in the ordinal order of their names, and a required `otherwise` that receives the `RawError` of a status the operation does not declare. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/AidellyAi/Core/ErrorResponse/RawError.cs`, namespace `AidellyAi.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/AidellyAi/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/AidellyAi/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a required credential that is not configured, or one that could not be applied, as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core result and error types — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 144 typed error classes in `src/AidellyAi/Errors/` | `TryGetRawError([NotNullWhen(true)] out RawError? error): bool` | `src/AidellyAi/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/AidellyAi/Core/ErrorResponse/RawError.cs` |
| `ApiResult<TResponse, TError>` — what every `…AsResult` sibling returns (namespace `AidellyAi.Core.Models`) | `StatusCode: HttpStatusCode` · `Headers: HttpResponseHeaders` · `ContentType: MediaTypeHeaderValue?` · `TryGetResponse([MaybeNullWhen(false)] out TResponse response): bool` · `TryGetError([MaybeNullWhen(false)] out TError error): bool` · `Match<TResult>(Func<TResponse, TResult> onSuccess, Func<TError, TResult> onFailure): TResult` · `Match(Action<TResponse> onSuccess, Action<TError> onFailure): void` · `Deconstruct(out bool isSuccess, [NotNullWhen(true)] out TResponse? response, [NotNullWhen(false)] out TError? error): void` · `GetResponseOrThrow(): TResponse` | `src/AidellyAi/Core/Models/ApiResult.cs` |

Every accessor over a reference-type payload, on a typed error and on a `OneOf`/`AnyOf` union alike, is `[NotNullWhen(true)] out T?`: read the value inside the `if`, where the compiler has narrowed it; a value-type payload (`long`, `JsonElement`) stays a bare `out`.

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    var response = await client.Accounts.ListAccounts(new ListAccountsRequest
    {
        XAidellyWorkspaceId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
}
catch (ApiException<ListAccountsError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetErrorEnvelope(out var error))
    {
        // Handle 401, 403, 429, 500
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**Every operation also has a no-throw sibling, `{Operation}AsResult`.** It takes the same parameters and returns `ApiResult<TResponse, TError>` — `Pageable<ApiResult<{Page}, TError>, {Item}>` for a paged operation — holding the response or the same `TError`, with `StatusCode` and `Headers` on a success as well as on an error. It still throws for everything except an error status. It also throws `ResponseDeserializationException` for an error status whose body does not match its declared type. Read a paged sibling with `.AsPages()`: enumerating its items directly stops at a failed page without surfacing the error.

```csharp
var result = await client.Accounts.ListAccountsAsResult(new ListAccountsRequest
{
    XAidellyWorkspaceId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
});
// result.StatusCode and result.Headers are set on a success and on an error
if (result.TryGetResponse(out var response))
{
    // success
}
else if (result.TryGetError(out var error))
{
    // Case A — typed error
    if (error.TryGetErrorEnvelope(out var payload))
    {
        // Handle 401, 403, 429, 500
    }
    else if (error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
```

Of **154 operations**, **144 are Case A (typed)** and **10 are Case B (raw)**.

---

## Operations — by controller (39 groups, 154 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names (with the serialization style where the spec declares one), return type, the `…AsResult` sibling, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Two forms** — `Op(…)` returns the response and throws on an error status; `OpAsResult(…)` takes the same parameters and returns `ApiResult<TResponse, TError>` | this page, Error-handling model | never — every operation has both; the block's **Result** line spells the sibling |
| **No SDK paging helper** — the call returns one response, not a `Pageable`, so the SDK never fetches a second page for you. | here; **dotnet-configuration-resilience** § *Pagination* (how to loop pages yourself, and the page cap) | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `Accounts` | 3 | [map/operations/Accounts.md](map/operations/Accounts.md) |
| `Activity` | 1 | [map/operations/Activity.md](map/operations/Activity.md) |
| `Analytics` | 5 | [map/operations/Analytics.md](map/operations/Analytics.md) |
| `ApprovalSettings` | 2 | [map/operations/ApprovalSettings.md](map/operations/ApprovalSettings.md) |
| `Approvals` | 4 | [map/operations/Approvals.md](map/operations/Approvals.md) |
| `Automations` | 6 | [map/operations/Automations.md](map/operations/Automations.md) |
| `Bio` | 1 | [map/operations/Bio.md](map/operations/Bio.md) |
| `Brand` | 16 | [map/operations/Brand.md](map/operations/Brand.md) |
| `BrandInterview` | 1 | [map/operations/BrandInterview.md](map/operations/BrandInterview.md) |
| `Calendar` | 6 | [map/operations/Calendar.md](map/operations/Calendar.md) |
| `Campaigns` | 1 | [map/operations/Campaigns.md](map/operations/Campaigns.md) |
| `ClientReviewLinks` | 3 | [map/operations/ClientReviewLinks.md](map/operations/ClientReviewLinks.md) |
| `Competitors` | 2 | [map/operations/Competitors.md](map/operations/Competitors.md) |
| `ConnectLinks` | 5 | [map/operations/ConnectLinks.md](map/operations/ConnectLinks.md) |
| `Connections` | 1 | [map/operations/Connections.md](map/operations/Connections.md) |
| `Creators` | 2 | [map/operations/Creators.md](map/operations/Creators.md) |
| `DestinationPresets` | 3 | [map/operations/DestinationPresets.md](map/operations/DestinationPresets.md) |
| `Drafts` | 5 | [map/operations/Drafts.md](map/operations/Drafts.md) |
| `Ecommerce` | 6 | [map/operations/Ecommerce.md](map/operations/Ecommerce.md) |
| `Ideas` | 2 | [map/operations/Ideas.md](map/operations/Ideas.md) |
| `ImageEditor` | 1 | [map/operations/ImageEditor.md](map/operations/ImageEditor.md) |
| `Inbox` | 9 | [map/operations/Inbox.md](map/operations/Inbox.md) |
| `Links` | 3 | [map/operations/Links.md](map/operations/Links.md) |
| `Media` | 2 | [map/operations/Media.md](map/operations/Media.md) |
| `Photos` | 1 | [map/operations/Photos.md](map/operations/Photos.md) |
| `PostApprovals` | 3 | [map/operations/PostApprovals.md](map/operations/PostApprovals.md) |
| `Posts` | 11 | [map/operations/Posts.md](map/operations/Posts.md) |
| `Prompts` | 2 | [map/operations/Prompts.md](map/operations/Prompts.md) |
| `Queues` | 3 | [map/operations/Queues.md](map/operations/Queues.md) |
| `ReportLinks` | 3 | [map/operations/ReportLinks.md](map/operations/ReportLinks.md) |
| `Reports` | 8 | [map/operations/Reports.md](map/operations/Reports.md) |
| `Repurpose` | 3 | [map/operations/Repurpose.md](map/operations/Repurpose.md) |
| `ScheduledPosts` | 5 | [map/operations/ScheduledPosts.md](map/operations/ScheduledPosts.md) |
| `Tasks` | 5 | [map/operations/Tasks.md](map/operations/Tasks.md) |
| `Usage` | 2 | [map/operations/Usage.md](map/operations/Usage.md) |
| `ViralTrends` | 1 | [map/operations/ViralTrends.md](map/operations/ViralTrends.md) |
| `WebhooksApi` | 4 | [map/operations/WebhooksApi.md](map/operations/WebhooksApi.md) |
| `WhiteLabel` | 2 | [map/operations/WhiteLabel.md](map/operations/WhiteLabel.md) |
| `Workspaces` | 11 | [map/operations/Workspaces.md](map/operations/Workspaces.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/AidellyAi/Models/`, `src/AidellyAi/Errors/` and `src/AidellyAi/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 300 | `src/AidellyAi/Models/` |
| Unions (`AnyOf`) — variant factories + `TryGet…` + `Match` | 4 | `src/AidellyAi/Models/AnyOf/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 93 | `src/AidellyAi/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 144 | `src/AidellyAi/Errors/` |
| Request records (one per operation that takes input; never serialized) | 149 | `src/AidellyAi/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read one variant via `TryGet…(out …)` or branch over all of them with the generated `Match`, which takes one `on{Variant}` handler per variant in declaration order and then `otherwise`, which receives the raw `JsonElement` of a value the SDK could not place: unions are open on read, so an unrecognised discriminator value or a body no variant accepts lands in `TryGetUnknown(out JsonElement)` and re-serializes verbatim; pass handlers by name, and treat an added or moved variant as a breaking change; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `AidellyAi` |
| Operation controllers (`src/AidellyAi/Api/`) | `AidellyAi.Api` |
| Records (`src/AidellyAi/Models/`) | `AidellyAi.Models` |
| Enums (`src/AidellyAi/Models/Enums/`) | `AidellyAi.Models.Enums` |
| AnyOf unions (`src/AidellyAi/Models/AnyOf/`) | `AidellyAi.Models.AnyOf` |
| Error classes (`src/AidellyAi/Errors/`) | `AidellyAi.Errors` |
| Request records (`src/AidellyAi/Requests/`) | `AidellyAi.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**Bearer token.** Set `options.BearerAuth = "<token>"`, or `options.BearerAuthProvider` to a delegate asked on every request.

**OAuth2 (authorization code).** Set `options.Oauth2` with client id, redirect URI and a `PromptForAuthorizationCode` callback; authorization at `https://app.aidelly.ai/api/mcp/oauth/authorize`, tokens from `https://app.aidelly.ai/api/mcp/oauth/token`.

Operation blocks name their credential in an **Auth** bullet; an operation whose spec declares no scheme carries no such bullet.

- `AND` — every credential listed must be configured; the call fails before anything is sent, naming each one that is not.
- `OR` — the first configured credential that applies is sent, in the order listed; a configured one that fails falls through to the next; when none is configured the call fails before anything is sent, naming all of them.
- `OR anonymous` — the operation accepts anonymous callers: it is authenticated when a whole alternative listed before it is configured (every credential in an AND group), and sent without credentials otherwise.
- `(scopes: …)` — the OAuth2 scopes the operation's token is requested with; a client-credentials scheme mints one token per scope set.

A required credential you never configured fails the call with `AuthSchemeException` before anything is sent, so a `401` on an operation that requires a credential means the server rejected the one that was sent. A credential option left `null` is read from an environment variable when the client is constructed; the README's **Credentials from environment variables** table names them. A value set in code always wins, including the placeholder assignments in the **Getting a client** sample; delete the line for any credential you supply through an environment variable.

**Environments.** `options.Environment` selects the target environment (`src/AidellyAi/Servers/ServerEnvironment.cs`):

| Environment | Hosting |
| --- | --- |
| `ServerEnvironment.Production` *(default)* | — |

**2 server groups.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `https://app.aidelly.ai/api/public/v1` | `options.Server.Default.Production.BaseUrl` |
| `AuthServer` | `https://app.aidelly.ai/api/mcp/oauth` | `options.Server.AuthServer.Production.BaseUrl` |

Retry/resilience is configurable via `options.Retry` (`RetryOptions`) and `options.Timeout`, the per-attempt timeout.

