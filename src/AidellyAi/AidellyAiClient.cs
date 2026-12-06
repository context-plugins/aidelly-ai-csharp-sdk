using System.Net.Http;
using AidellyAi.Api;
using AidellyAi.Core;
using AidellyAi.Core.Configuration;
using AidellyAi.Core.Logging;
using AidellyAi.Core.Models;

namespace AidellyAi;

/// <summary>
/// Customer-facing API for publishing and scheduling social posts through Aidelly.
/// All responses use <c>{ success, data | error, request_id }</c>.
/// <para>
/// This API is optimized for single-user project integrations and AI agents:
/// - deterministic error codes
/// - required idempotency on writes
/// - plan-aware rate-limit headers on authenticated responses
/// </para>
/// </summary>
public sealed class AidellyAiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AidellyAiClient(HttpClient httpClient, AidellyAiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AidellyAiClient/1.1.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.1.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AIDELLY_AI_LOG"),
            "AidellyAiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options, _server, _rawClient, urlFactory);
    }

    public Accounts Accounts => field ??= new Accounts(_rawClient, _server, _auth);

    /// <summary>
    /// Workspace activity audit trail (#2005). Read-only access to historical events.
    /// Requires <c>activity:read</c> scope.
    /// </summary>
    public Activity Activity => field ??= new Activity(_rawClient, _server, _auth);

    public Analytics Analytics => field ??= new Analytics(_rawClient, _server, _auth);

    /// <summary>
    /// Workspace approval gate settings — the "require member approval"
    /// toggle that drives the Team Approvals queue. Public API preview.
    /// </summary>
    public ApprovalSettings ApprovalSettings => field ??= new ApprovalSettings(_rawClient, _server, _auth);

    public Approvals Approvals => field ??= new Approvals(_rawClient, _server, _auth);

    public Automations Automations => field ??= new Automations(_rawClient, _server, _auth);

    public Bio Bio => field ??= new Bio(_rawClient, _server, _auth);

    public Brand Brand => field ??= new Brand(_rawClient, _server, _auth);

    /// <summary>
    /// Brand Interview question track generator (#812). Public API preview.
    /// </summary>
    public BrandInterview BrandInterview => field ??= new BrandInterview(_rawClient, _server, _auth);

    public Calendar Calendar => field ??= new Calendar(_rawClient, _server, _auth);

    /// <summary>
    /// Content campaigns (#1351) — the grouping/reporting dimension posts are
    /// tagged with. Deleting a campaign that publish history references
    /// soft-deletes it so the history keeps its grouping (#2590).
    /// </summary>
    public Campaigns Campaigns => field ??= new Campaigns(_rawClient, _server, _auth);

    /// <summary>
    /// Client review portal links (#1347). Allow clients to review and provide feedback
    /// on posts before publication, without requiring an Aidelly account.
    /// </summary>
    public ClientReviewLinks ClientReviewLinks => field ??= new ClientReviewLinks(_rawClient, _server, _auth);

    public Competitors Competitors => field ??= new Competitors(_rawClient, _server, _auth);

    public ConnectLinks ConnectLinks => field ??= new ConnectLinks(_rawClient, _server, _auth);

    public Connections Connections => field ??= new Connections(_rawClient, _server, _auth);

    public Creators Creators => field ??= new Creators(_rawClient, _server, _auth);

    /// <summary>
    /// Multi-channel posting presets (#1351). Fan one post out to multiple
    /// accounts/platforms with per-channel customization.
    /// </summary>
    public DestinationPresets DestinationPresets => field ??= new DestinationPresets(_rawClient, _server, _auth);

    /// <summary>
    /// Post drafts — work-in-progress content saved for later composition.
    /// Drafts are never published; they exist solely for planning and editing.
    /// Use the <c>draft_planned_for</c> field to position drafts on the content calendar.
    /// Requires <c>drafts:read</c> or <c>drafts:write</c> scopes.
    /// </summary>
    public Drafts Drafts => field ??= new Drafts(_rawClient, _server, _auth);

    /// <summary>
    /// E-commerce store connections (Shopify, WooCommerce, Etsy, Wix) and
    /// product browsing. Public API preview — route handlers ship in a
    /// follow-up release; in-app behavior already lives at /api/ecommerce/*.
    /// </summary>
    public Ecommerce Ecommerce => field ??= new Ecommerce(_rawClient, _server, _auth);

    public Ideas Ideas => field ??= new Ideas(_rawClient, _server, _auth);

    public ImageEditor ImageEditor => field ??= new ImageEditor(_rawClient, _server, _auth);

    public Inbox Inbox => field ??= new Inbox(_rawClient, _server, _auth);

    public Links Links => field ??= new Links(_rawClient, _server, _auth);

    public Media Media => field ??= new Media(_rawClient, _server, _auth);

    public Photos Photos => field ??= new Photos(_rawClient, _server, _auth);

    /// <summary>
    /// Team Approvals queue and audit events (#788). List pending posts, approve or
    /// reject them, and read the audit trail. Requires <c>approvals:read</c> / <c>approvals:write</c>.
    /// </summary>
    public PostApprovals PostApprovals => field ??= new PostApprovals(_rawClient, _server, _auth);

    /// <summary>
    /// Post creation, scheduling, and management. Includes comments (discussions)
    /// for threaded collaboration on post drafts. Requires <c>posts:read</c> or <c>posts:write</c>;
    /// comments additionally require <c>comments:read</c> or <c>comments:write</c> scopes.
    /// </summary>
    public Posts Posts => field ??= new Posts(_rawClient, _server, _auth);

    /// <summary>
    /// Prompt library execution for AI-generated content (#2005).
    /// Run prompts with custom inputs and receive generated output.
    /// Listing requires <c>prompts:read</c>; running requires <c>prompts:write</c>.
    /// </summary>
    public Prompts Prompts => field ??= new Prompts(_rawClient, _server, _auth);

    /// <summary>
    /// Recurring content scheduling queues (#1351). Define weekly time slots
    /// where posts are automatically published.
    /// </summary>
    public Queues Queues => field ??= new Queues(_rawClient, _server, _auth);

    public ReportLinks ReportLinks => field ??= new ReportLinks(_rawClient, _server, _auth);

    /// <summary>
    /// Analytics report share links and distribution (#1354).
    /// </summary>
    public Reports Reports => field ??= new Reports(_rawClient, _server, _auth);

    public Repurpose Repurpose => field ??= new Repurpose(_rawClient, _server, _auth);

    /// <summary>
    /// Scheduled posts API, including compose-time auto-recycle (#847) and
    /// the self-healing publish audit trail (#852). Public API preview.
    /// </summary>
    public ScheduledPosts ScheduledPosts => field ??= new ScheduledPosts(_rawClient, _server, _auth);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server, _auth);

    public Usage Usage => field ??= new Usage(_rawClient, _server, _auth);

    public ViralTrends ViralTrends => field ??= new ViralTrends(_rawClient, _server, _auth);

    public WebhooksApi WebhooksApi => field ??= new WebhooksApi(_rawClient, _server, _auth);

    /// <summary>
    /// Agency white-label branding configuration (#1644). Manage logos, colors, emails,
    /// and visibility toggles for white-label agency tenants.
    /// </summary>
    public WhiteLabel WhiteLabel => field ??= new WhiteLabel(_rawClient, _server, _auth);

    public Workspaces Workspaces => field ??= new Workspaces(_rawClient, _server, _auth);
}
