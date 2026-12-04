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
using AicontentdropCom.Requests.ModelsApi;

namespace AicontentdropCom.Api;

/// <summary>
/// Model catalogue and credit-cost estimates
/// </summary>
public sealed class ModelsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal ModelsApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Cost estimate for many models at once
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1ModelsCostResponseEstimateCostBatch"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EstimateCostBatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Quote up to 50 model/quantity pairs in one request. Read-only — it never starts a generation. An agent planning a batch would otherwise loop the single-model endpoint and spend its rate-limit budget on arithmetic. A bad line returns a per-item error instead of failing the whole batch.
    /// </remarks>
    public Task<V1ModelsCostResponseEstimateCostBatch> EstimateCostBatch(EstimateCostBatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/models/cost"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<V1ModelsCostResponseEstimateCostBatch>(),
            EstimateCostBatchError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Credit cost estimate for a model
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1ModelsCostResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EstimateModelCostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Quote the credit cost of one or more generations with a model before committing. Dashed IDs are normalized to underscores. No API key required; sending one is accepted and simply identifies the caller.
    /// </remarks>
    public Task<V1ModelsCostResponse> EstimateModelCost(EstimateModelCostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/models/{id}/cost"),
            [new TemplateParam("id", request.Id)],
            [new Param("quantity", request.Quantity)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1ModelsCostResponse>(),
            EstimateModelCostError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Model catalogue with credit costs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1ModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListModelsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every generation model available on the platform with its flat per-generation credit cost. Model IDs use underscores (e.g. <c>kling_3_0</c>, <c>veo_3_fast</c>); dashed forms are accepted everywhere and normalized. No API key required; sending one is accepted and simply identifies the caller.
    /// </remarks>
    public Task<V1ModelsResponse> ListModels(ListModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/models"),
            [],
            [new Param("type", request.Type), new Param("max_credits", request.MaxCredits)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1ModelsResponse>(),
            ListModelsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Plans, prices, credit packs, and the free tier
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Plans"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPlansError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Subscription plans with their monthly price and credit allocation, the one-time top-up packs, and the free tier, derived from the same constants checkout bills against. No API key required. Use this instead of scraping the pricing page, and /v1/models for what a credit buys on each model.
    /// </remarks>
    public Task<Plans> ListPlans(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/plans"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Plans>(),
            ListPlansError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
