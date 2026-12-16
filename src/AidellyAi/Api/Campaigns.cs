using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core;
using AidellyAi.Core.Authentication;
using AidellyAi.Core.Exceptions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Request;
using AidellyAi.Core.Response;
using AidellyAi.Errors;
using AidellyAi.Models;
using AidellyAi.Requests.Campaigns;

namespace AidellyAi.Api;

/// <summary>
/// Content campaigns (#1351) — the grouping/reporting dimension posts are
/// tagged with. Deleting a campaign that publish history references
/// soft-deletes it so the history keeps its grouping (#2590).
/// </summary>
public sealed class Campaigns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Campaigns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a content campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCampaignError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a content campaign grouping.
    /// <para>
    /// The campaign is hard-deleted when nothing references it. When scheduled
    /// or published posts still point at the campaign
    /// (<c>scheduled_posts.content_campaign_id</c>), the campaign is soft-deleted
    /// instead so that publish history keeps its grouping — the response's
    /// <c>soft_deleted</c> flag reports which branch ran. Either way the campaign
    /// disappears from every read path.
    /// </para>
    /// <para>
    /// Unknown ids, already-deleted ids, and ids belonging to another workspace
    /// all return 404 — there is no distinct code for "exists but not yours".
    /// </para>
    /// </remarks>
    public Task<CampaignsResponse> DeleteCampaign(DeleteCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/campaigns/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignsResponse>(),
            DeleteCampaignError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a content campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CampaignsResponse"/> of <see cref="DeleteCampaignError"/> instance.</returns>
    /// <remarks>
    /// Deletes a content campaign grouping.
    /// <para>
    /// The campaign is hard-deleted when nothing references it. When scheduled
    /// or published posts still point at the campaign
    /// (<c>scheduled_posts.content_campaign_id</c>), the campaign is soft-deleted
    /// instead so that publish history keeps its grouping — the response's
    /// <c>soft_deleted</c> flag reports which branch ran. Either way the campaign
    /// disappears from every read path.
    /// </para>
    /// <para>
    /// Unknown ids, already-deleted ids, and ids belonging to another workspace
    /// all return 404 — there is no distinct code for "exists but not yours".
    /// </para>
    /// </remarks>
    public Task<ApiResult<CampaignsResponse, DeleteCampaignError>> DeleteCampaignAsResult(DeleteCampaignRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/campaigns/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignsResponse>(),
            DeleteCampaignError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
