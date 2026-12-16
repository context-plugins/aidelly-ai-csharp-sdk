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
using AidellyAi.Requests.Reports;

namespace AidellyAi.Api;

/// <summary>
/// Analytics report share links and distribution (#1354).
/// </summary>
public sealed class Reports
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Reports(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsResponseWithDataAsDataReportsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a report for a date range and synchronously build its analytics snapshot from the workspace's connected accounts. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ReportsResponseWithDataAsDataReportsResponse> CreateReport(CreateReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportsResponseWithDataAsDataReportsResponse>(),
            CreateReportError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsResponseWithDataAsDataReportsResponse"/> of <see cref="CreateReportError"/> instance.</returns>
    /// <remarks>
    /// Create a report for a date range and synchronously build its analytics snapshot from the workspace's connected accounts. Retry-safe: a repeat call with the same idempotency_key returns the original result.
    /// </remarks>
    public Task<ApiResult<ReportsResponseWithDataAsDataReportsResponse, CreateReportError>> CreateReportAsResult(CreateReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportsResponseWithDataAsDataReportsResponse>(),
            CreateReportError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create report schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsSchedulesResponseCreateReportSchedule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReportScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new report schedule. Soft-capped at 10 active schedules per workspace.
    /// </remarks>
    public Task<ReportsSchedulesResponseCreateReportSchedule> CreateReportSchedule(CreateReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports/schedules"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportsSchedulesResponseCreateReportSchedule>(),
            CreateReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create report schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsSchedulesResponseCreateReportSchedule"/> of <see cref="CreateReportScheduleError"/> instance.</returns>
    /// <remarks>
    /// Create a new report schedule. Soft-capped at 10 active schedules per workspace.
    /// </remarks>
    public Task<ApiResult<ReportsSchedulesResponseCreateReportSchedule, CreateReportScheduleError>> CreateReportScheduleAsResult(CreateReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports/schedules"),
            [],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportsSchedulesResponseCreateReportSchedule>(),
            CreateReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete (soft-delete) report schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsSchedulesResponseDeleteReportSchedule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteReportScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Soft-delete a report schedule (sets active=false, idempotent).
    /// </remarks>
    public Task<ReportsSchedulesResponseDeleteReportSchedule> DeleteReportSchedule(DeleteReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports/schedules/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsSchedulesResponseDeleteReportSchedule>(),
            DeleteReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete (soft-delete) report schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsSchedulesResponseDeleteReportSchedule"/> of <see cref="DeleteReportScheduleError"/> instance.</returns>
    /// <remarks>
    /// Soft-delete a report schedule (sets active=false, idempotent).
    /// </remarks>
    public Task<ApiResult<ReportsSchedulesResponseDeleteReportSchedule, DeleteReportScheduleError>> DeleteReportScheduleAsResult(DeleteReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports/schedules/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsSchedulesResponseDeleteReportSchedule>(),
            DeleteReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get report by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsResponseWithDataAsDataReportsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a single report by ID (workspace-scoped).
    /// </remarks>
    public Task<ReportsResponseWithDataAsDataReportsResponse> GetReport(GetReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsResponseWithDataAsDataReportsResponse>(),
            GetReportError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get report by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsResponseWithDataAsDataReportsResponse"/> of <see cref="GetReportError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a single report by ID (workspace-scoped).
    /// </remarks>
    public Task<ApiResult<ReportsResponseWithDataAsDataReportsResponse, GetReportError>> GetReportAsResult(GetReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsResponseWithDataAsDataReportsResponse>(),
            GetReportError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get schedule by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsSchedulesResponseGetReportSchedule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReportScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a single report schedule by ID (workspace-scoped).
    /// </remarks>
    public Task<ReportsSchedulesResponseGetReportSchedule> GetReportSchedule(GetReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports/schedules/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsSchedulesResponseGetReportSchedule>(),
            GetReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get schedule by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsSchedulesResponseGetReportSchedule"/> of <see cref="GetReportScheduleError"/> instance.</returns>
    /// <remarks>
    /// Retrieve a single report schedule by ID (workspace-scoped).
    /// </remarks>
    public Task<ApiResult<ReportsSchedulesResponseGetReportSchedule, GetReportScheduleError>> GetReportScheduleAsResult(GetReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports/schedules/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsSchedulesResponseGetReportSchedule>(),
            GetReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List report schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsSchedulesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReportSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all report schedules in the workspace with pagination and active status filtering.
    /// </remarks>
    public Task<ReportsSchedulesResponse> ListReportSchedules(ListReportSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports/schedules"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("active", request.Active),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsSchedulesResponse>(),
            ListReportSchedulesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List report schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsSchedulesResponse"/> of <see cref="ListReportSchedulesError"/> instance.</returns>
    /// <remarks>
    /// List all report schedules in the workspace with pagination and active status filtering.
    /// </remarks>
    public Task<ApiResult<ReportsSchedulesResponse, ListReportSchedulesError>> ListReportSchedulesAsResult(ListReportSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports/schedules"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("active", request.Active),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsSchedulesResponse>(),
            ListReportSchedulesError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReportsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all reports in the workspace with pagination.
    /// </remarks>
    public Task<ReportsResponse> ListReports(ListReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsResponse>(),
            ListReportsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workspace reports
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsResponse"/> of <see cref="ListReportsError"/> instance.</returns>
    /// <remarks>
    /// List all reports in the workspace with pagination.
    /// </remarks>
    public Task<ApiResult<ReportsResponse, ListReportsError>> ListReportsAsResult(ListReportsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("cursor", request.Cursor),
            ],
            [new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReportsResponse>(),
            ListReportsError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update report schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReportsSchedulesResponseUpdateReportSchedule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateReportScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a report schedule (idempotent).
    /// </remarks>
    public Task<ReportsSchedulesResponseUpdateReportSchedule> UpdateReportSchedule(UpdateReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reports/schedules/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportsSchedulesResponseUpdateReportSchedule>(),
            UpdateReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update report schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ReportsSchedulesResponseUpdateReportSchedule"/> of <see cref="UpdateReportScheduleError"/> instance.</returns>
    /// <remarks>
    /// Update a report schedule (idempotent).
    /// </remarks>
    public Task<ApiResult<ReportsSchedulesResponseUpdateReportSchedule, UpdateReportScheduleError>> UpdateReportScheduleAsResult(UpdateReportScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reports/schedules/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
                new HeaderParam("x-aidelly-workspace-id", request.XAidellyWorkspaceId),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ReportsSchedulesResponseUpdateReportSchedule>(),
            UpdateReportScheduleError.Response,
            AuthScheme.Any(_auth.BearerAuth, _auth.Oauth2),
            requestOptions,
            cancellationToken);
}
