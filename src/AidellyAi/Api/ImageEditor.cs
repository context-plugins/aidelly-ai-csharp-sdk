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
using AidellyAi.Requests.ImageEditor;

namespace AidellyAi.Api;

public sealed class ImageEditor
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ImageEditor(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List saved image-editor outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListImageEditorOutputsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the workspace's saved AI-generated and edited image outputs,
    /// freshest first.
    /// </remarks>
    public Task<GenericListResponse> ListImageEditorOutputs(ListImageEditorOutputsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/image-editor/outputs"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListImageEditorOutputsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List saved image-editor outputs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GenericListResponse"/> of <see cref="ListImageEditorOutputsError"/> instance.</returns>
    /// <remarks>
    /// Returns the workspace's saved AI-generated and edited image outputs,
    /// freshest first.
    /// </remarks>
    public Task<ApiResult<GenericListResponse, ListImageEditorOutputsError>> ListImageEditorOutputsAsResult(ListImageEditorOutputsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/image-editor/outputs"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericListResponse>(),
            ListImageEditorOutputsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
