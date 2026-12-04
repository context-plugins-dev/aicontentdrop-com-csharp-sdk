using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AicontentdropCom.Core;
using AicontentdropCom.Core.Exceptions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Request;
using AicontentdropCom.Core.Response;
using AicontentdropCom.Errors;
using AicontentdropCom.Models;
using AicontentdropCom.Requests.Generation;

namespace AicontentdropCom.Api;

/// <summary>
/// Start and poll video/image generations (submit-and-poll)
/// </summary>
public sealed class Generation
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Generation(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Start an image generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenerationAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateImageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generates an image. Same authentication, billing, and error conventions as video generation. Model IDs come from GET /v1/models?type=image.
    /// <para>
    /// <b>Async contract:</b> returns 202 with a <c>Location</c> header pointing at the poll URL; poll every ~5 seconds until <c>status</c> is <c>completed</c> or <c>failed</c>. <b>Idempotency:</b> send <c>Idempotency-Key</c> so a retry cannot double-charge. <b>Sandbox:</b> send <c>X-Sandbox: true</c> to rehearse without spending credits.
    /// </para>
    /// </remarks>
    public Task<GenerationAccepted> GenerateImage(GenerateImageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/generate/image"),
            [],
            [new Param("sandbox", request.Sandbox)],
            [
                new HeaderParam("X-Sandbox", request.XSandbox),
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerationAccepted>(),
            GenerateImageError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start a video generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenerationAccepted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GenerateVideoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits a video generation and returns immediately with status <c>generating</c>. Poll GET /v1/videos/{id} (every ~5 seconds) until status is <c>completed</c> (video_url populated) or <c>failed</c>. Credits are deducted only on success. This endpoint shares its implementation with the website, so safety checks, model fallback, and credit accounting are identical; its error shape is <c>{"error": ""}</c>.
    /// <para>
    /// <b>Async contract:</b> returns 202 with a <c>Location</c> header pointing at the poll URL; poll every ~5 seconds until <c>status</c> is <c>completed</c> or <c>failed</c>. <b>Idempotency:</b> send <c>Idempotency-Key</c> so a retry cannot double-charge. <b>Sandbox:</b> send <c>X-Sandbox: true</c> to rehearse without spending credits.
    /// </para>
    /// </remarks>
    public Task<GenerationAccepted> GenerateVideo(GenerateVideoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/generate/video"),
            [],
            [new Param("sandbox", request.Sandbox)],
            [
                new HeaderParam("X-Sandbox", request.XSandbox),
                new HeaderParam("Idempotency-Key", request.IdempotencyKey),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GenerationAccepted>(),
            GenerateVideoError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Poll a generation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Video"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVideoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The polling half of submit-and-poll. status moves generating → completed (video_url populated) or → failed (error_message populated). Videos owned by other accounts read as 404.
    /// </remarks>
    public Task<Video> GetVideo(GetVideoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/videos/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Video>(),
            GetVideoError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List recent generations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1VideosResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVideosError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Recent video generations for the account, newest first. Page by following <c>next_cursor</c> until it is null.
    /// </remarks>
    public Task<V1VideosResponse> ListVideos(ListVideosRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/videos"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1VideosResponse>(),
            ListVideosError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
