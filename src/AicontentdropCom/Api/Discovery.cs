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
using AicontentdropCom.Requests.Discovery;

namespace AicontentdropCom.Api;

/// <summary>
/// Unauthenticated index and capability discovery
/// </summary>
public sealed class Discovery
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Discovery(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Natural-language query (NLWeb)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AskNaturalLanguageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Ask a natural-language question about the model catalogue or our published guides and get Schema.org-shaped JSON results. Implements the NLWeb /ask convention (github.com/microsoft/NLWeb). Read-only, no API key, keyword-routed (no LLM call), 60 requests/minute. Use it for discovery; use POST /v1/generate/video to actually generate. Set <c>prefer.streaming: true</c> (or send <c>Accept: text/event-stream</c>) for an SSE response with <c>start</c>, <c>result</c>, and <c>complete</c> events.
    /// </remarks>
    public Task<AskResponse> AskNaturalLanguage(AskNaturalLanguageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ask"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AskResponse>(),
            AskNaturalLanguageError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Natural-language query (NLWeb, query-string form)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AskNaturalLanguageGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Identical to POST /ask, with the question supplied as the <c>query</c> query-string parameter. Provided because some agent HTTP clients cannot send a request body on a discovery call.
    /// </remarks>
    public Task<AskResponse> AskNaturalLanguageGet(AskNaturalLanguageGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ask"),
            [],
            [new Param("query", request.Query)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AskResponse>(),
            AskNaturalLanguageGetError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Importable agent skills index
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentSkillsIndex"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentSkillsIndexError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Agent Skills Discovery index (v0.2.0 schema): downloadable SKILL.md guides with SHA-256 digests, covering AI video prompt craft, 30-second UGC ad scripting, and AI video model selection. Artifacts live under /agent-skills/{name}.md.
    /// </remarks>
    public Task<AgentSkillsIndex> GetAgentSkillsIndex(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/.well-known/agent-skills/index.json"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AgentSkillsIndex>(),
            GetAgentSkillsIndexError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Machine-readable API index
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="V1Response"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiIndexError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Unauthenticated index of the /v1 surface: endpoint list, authentication scheme, documentation URL, and the MCP endpoint. The starting point for an agent that only knows the domain.
    /// </remarks>
    public Task<V1Response> GetApiIndex(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<V1Response>(),
            GetApiIndexError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
