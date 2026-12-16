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
using AidellyAi.Requests.Tasks;

namespace AidellyAi.Api;

public sealed class Tasks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Tasks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new task in the workspace.
    /// <para>
    /// Note: Recurrence and suggestion fields are not exposed in v1 API.
    /// </para>
    /// </remarks>
    public Task<TaskEnvelope> CreateTask(CreateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TaskEnvelope>(),
            CreateTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TaskEnvelope"/> of <see cref="CreateTaskError"/> instance.</returns>
    /// <remarks>
    /// Creates a new task in the workspace.
    /// <para>
    /// Note: Recurrence and suggestion fields are not exposed in v1 API.
    /// </para>
    /// </remarks>
    public Task<ApiResult<TaskEnvelope, CreateTaskError>> CreateTaskAsResult(CreateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tasks"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TaskEnvelope>(),
            CreateTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TasksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Soft-deletes a task. The task is hidden but can be restored.
    /// </remarks>
    public Task<TasksResponse> DeleteTask(DeleteTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<TasksResponse>(),
            DeleteTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TasksResponse"/> of <see cref="DeleteTaskError"/> instance.</returns>
    /// <remarks>
    /// Soft-deletes a task. The task is hidden but can be restored.
    /// </remarks>
    public Task<ApiResult<TasksResponse, DeleteTaskError>> DeleteTaskAsResult(DeleteTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<TasksResponse>(),
            DeleteTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get task details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a single task by ID, including full details, attachments, and activity history.
    /// </remarks>
    public Task<TaskEnvelope> GetTask(GetTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskEnvelope>(),
            GetTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get task details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TaskEnvelope"/> of <see cref="GetTaskError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a single task by ID, including full details, attachments, and activity history.
    /// </remarks>
    public Task<ApiResult<TaskEnvelope, GetTaskError>> GetTaskAsResult(GetTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskEnvelope>(),
            GetTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskListEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns tasks in the workspace with optional filtering by status, assignee, or ownership.
    /// Supports offset pagination (limit ≤ 200, default 50).
    /// <para>
    /// Filters:
    /// - <c>status</c>: Comma-separated task statuses (todo, in_progress, blocked, done, canceled).
    /// - <c>assignee</c>: UUID of assignee to filter by.
    /// - <c>mine</c>: When true, returns only tasks assigned to the caller and filters to open statuses.
    /// - <c>include_completed</c>: When true, includes done and canceled tasks.
    /// - <c>limit</c>: Page size (1–200, default 50).
    /// - <c>offset</c>: Pagination offset (≥ 0, default 0).
    /// </para>
    /// </remarks>
    public Task<TaskListEnvelope> ListTasks(ListTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks"),
            [],
            [
                new Param("status", request.Status),
                new Param("assignee", request.Assignee),
                new Param("mine", request.Mine),
                new Param("include_completed", request.IncludeCompleted),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskListEnvelope>(),
            ListTasksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TaskListEnvelope"/> of <see cref="ListTasksError"/> instance.</returns>
    /// <remarks>
    /// Returns tasks in the workspace with optional filtering by status, assignee, or ownership.
    /// Supports offset pagination (limit ≤ 200, default 50).
    /// <para>
    /// Filters:
    /// - <c>status</c>: Comma-separated task statuses (todo, in_progress, blocked, done, canceled).
    /// - <c>assignee</c>: UUID of assignee to filter by.
    /// - <c>mine</c>: When true, returns only tasks assigned to the caller and filters to open statuses.
    /// - <c>include_completed</c>: When true, includes done and canceled tasks.
    /// - <c>limit</c>: Page size (1–200, default 50).
    /// - <c>offset</c>: Pagination offset (≥ 0, default 0).
    /// </para>
    /// </remarks>
    public Task<ApiResult<TaskListEnvelope, ListTasksError>> ListTasksAsResult(ListTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tasks"),
            [],
            [
                new Param("status", request.Status),
                new Param("assignee", request.Assignee),
                new Param("mine", request.Mine),
                new Param("include_completed", request.IncludeCompleted),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskListEnvelope>(),
            ListTasksError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates one or more fields of an existing task. Fields not in the request body are left unchanged.
    /// </remarks>
    public Task<TaskEnvelope> UpdateTask(UpdateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TaskEnvelope>(),
            UpdateTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TaskEnvelope"/> of <see cref="UpdateTaskError"/> instance.</returns>
    /// <remarks>
    /// Updates one or more fields of an existing task. Fields not in the request body are left unchanged.
    /// </remarks>
    public Task<ApiResult<TaskEnvelope, UpdateTaskError>> UpdateTaskAsResult(UpdateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/tasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TaskEnvelope>(),
            UpdateTaskError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
