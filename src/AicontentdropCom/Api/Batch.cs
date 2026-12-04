using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AicontentdropCom.Core;
using AicontentdropCom.Core.Authentication;
using AicontentdropCom.Core.Exceptions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Request;
using AicontentdropCom.Core.Response;
using AicontentdropCom.Errors;
using AicontentdropCom.Models;
using AicontentdropCom.Requests.Batch;

namespace AicontentdropCom.Api;

/// <summary>
/// Run many read operations in one request instead of looping.
/// </summary>
public sealed class Batch
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Batch(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Run several read operations in one request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1BatchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RunBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Dispatches up to 20 GET operations against the public read surface and returns their results in one envelope, so an agent acting on many items does not spend one request per item.
    /// <para>
    /// <b>Reads only.</b> Generation is deliberately not batchable: a partial failure in a batch of money-spending calls leaves credits nobody can account for, so each generation keeps its own request and its own <c>Idempotency-Key</c>.
    /// </para>
    /// <para>
    /// <b>Per-item status.</b> An operation that fails carries its own <c>status</c> and <c>error</c>; the envelope is still 200. No API key is required for the paths it accepts.
    /// </para>
    /// </remarks>
    public Task<V1BatchResponse> RunBatch(RunBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/batch"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V1BatchResponse>(),
            RunBatchError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
