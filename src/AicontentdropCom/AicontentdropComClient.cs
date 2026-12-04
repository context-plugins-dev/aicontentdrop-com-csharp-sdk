using System.Net.Http;
using AicontentdropCom.Api;
using AicontentdropCom.Core;
using AicontentdropCom.Core.Configuration;
using AicontentdropCom.Core.Logging;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom;

/// <summary>
/// The public REST API of https://aicontentdrop.com — generate AI video and images programmatically on your own account.
/// <para>
/// <b>Authentication</b>: an API key created in your dashboard (Settings → Integrations). Keys look like <c>acd_live_…</c> and are sent as <c>Authorization: Bearer</c>. The index and the model catalogue need no key at all; everything that touches an account or spends credits does.
/// </para>
/// <para>
/// <b>Generation is submit-and-poll</b>: POST returns a record immediately with status <c>generating</c>, then GET /v1/videos/{id} until <c>completed</c>. Credits are flat per model and are only charged on success — safety blocks, provider failures, and timeouts cost nothing.
/// </para>
/// <para>
/// <b>Rate limits</b>: 120 requests/minute. Every response carries <c>RateLimit-Limit</c>, <c>RateLimit-Remaining</c>, and <c>RateLimit-Reset</c>; a 429 additionally sends <c>Retry-After</c> (seconds).
/// </para>
/// <para>
/// <b>Errors</b> are always structured JSON, never HTML. /v1 read endpoints return <c>{"error": {"code", "message"}}</c>; the generation endpoints (shared with the website) return <c>{"error": "", "code"?: ""}</c>.
/// </para>
/// <para>
/// <b>Versioning</b>: the version is in the URL path (<c>/v1</c>). A breaking change ships as a new path segment; the previous version keeps working for at least 180 days and is announced with <c>Deprecation</c> and <c>Sunset</c> response headers (RFC 9745 / RFC 8594) before it is removed. Policy: https://aicontentdrop.com/developers#versioning
/// </para>
/// <para>
/// <b>Other protocols over the same capabilities</b>: MCP (Streamable HTTP) at POST /mcp, manifest at /.well-known/mcp.json; A2A (JSON-RPC 2.0) at POST /a2a; NLWeb at POST /ask. The read-only text/markdown content surface is documented separately at https://aicontentdrop.com/openapi-content.json.
/// </para>
/// <para>
/// <b>Batch</b>: <c>POST /v1/batch</c> runs up to 20 read operations in one request; <c>POST /v1/models/cost</c> quotes up to 50 model/quantity pairs. Generation is never batched — see the endpoint description for why.
/// </para>
/// <para>
/// <b>Sandbox</b>: send <c>X-Sandbox: true</c> on either generation endpoint, with or without a key, to rehearse the call for free.
/// </para>
/// <para>
/// <b>GraphQL</b>: the same data is served at <c>POST https://aicontentdrop.com/graphql</c> with open introspection, Relay connections, and typed errors. SDL at https://aicontentdrop.com/graphql/schema.graphql, documentation at https://aicontentdrop.com/docs/graphql.
/// </para>
/// </summary>
public sealed class AicontentdropComClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AicontentdropComClient(HttpClient httpClient, AicontentdropComClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AicontentdropComClient/2.7.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2.7.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AICONTENTDROP_COM_LOG"),
            "AicontentdropComClient",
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
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// API-key identity and credit balance
    /// </summary>
    public Account Account => field ??= new Account(_rawClient, _server, _auth);

    public AuthenticationApi AuthenticationApi => field ??= new AuthenticationApi(_rawClient, _server);

    /// <summary>
    /// Run many read operations in one request instead of looping.
    /// </summary>
    public Batch Batch => field ??= new Batch(_rawClient, _server);

    /// <summary>
    /// Unauthenticated index and capability discovery
    /// </summary>
    public Discovery Discovery => field ??= new Discovery(_rawClient, _server);

    /// <summary>
    /// A drop is one piece of work that runs from research through concepts, a plan, generation and assembly without the caller moving it between endpoints. Available to accounts enabled for drops; every path here answers <c>404 not_found</c> on an account that is not, so an unlisted caller cannot tell the surface apart from one that does not exist. <b>One verb.</b> POST /v1/engine/chat is the only endpoint that does work: research, concepts, a storyboard, a board, a render or a scheduled post are all asked for in words, and the engine picks the phase itself. The rest read a drop or a reference, answer a question, decide a spend, act on one thing a drop made, or stop it. <b>Nothing spends without a decision.</b> A step that would charge credits is priced with a signed quote and parked until POST /v1/engine/runs/{id}/approve answers it. The quote fixes the credit ceiling and lapses after a few minutes; a lapsed quote is refused and the engine prices the step again by itself, so read the drop for the current <c>quote_id</c> rather than asking for the step a second time. Credits are charged only when a step succeeds. A request that could release a charge needs an API key with the <c>generations:create</c> scope, and one without it is answered 403 <c>INSUFFICIENT_SCOPE</c>. Starting a drop needs the Professional plan or higher (402 <c>PLAN_REQUIRED</c>), and messages and new drops are counted per account per day (429 <c>DAILY_LIMIT</c>, with <c>reset_at</c>). <c>X-Sandbox: true</c> is refused on every path here with 400 <c>SANDBOX_UNSUPPORTED</c>: opening a drop costs nothing by itself, so there is nothing to rehearse. <b>From a reference.</b> POST /v1/engine/analyze reads an image or a clip the caller has the rights to into words: the shots, the cast, the look, any lines, and a reference class. It costs no credits, is capped per account per day, needs <c>canvas:write</c> on an API key, and never returns the media (the file is deleted once it is read); GET /v1/engine/references/{id} reads the words back. An image or a clip of up to 30 seconds is answered with the words; a longer clip is answered 202 and read in the background, and GET /v1/engine/references/{id} reaches <c>ready</c>, or <c>failed</c> with <c>error_message</c>, by itself. To make something from it, send the first message to POST /v1/engine/chat with <c>brief.reference</c> set to <c>{"kind": "upload", "url": }</c>: the drop takes the reading as its first step, at no charge. A drop started while a long clip is still being read waits for that reading, and reads the clip itself if the background reading was lost. Sending the <c>facts</c> back as <c>brief.reference_facts</c> skips that step; both <c>brief.reference_class</c> and <c>brief.reference_facts</c> are dropped while reference reading is off for the account. <c>features.reference_intake</c> on GET /v1/engine/lanes says whether this account may send references. <b>Reviewed pieces.</b> Where <c>features.judge</c> is on, each finished video, image and ad carries <c>review</c>: a 0-100 score, a verdict, the reasons and the notes. A retry the review proposes is an ordinary step in <c>tasks</c>, with <c>retry_of</c> naming the step it makes again; it waits for POST /v1/engine/runs/{id}/approve with its own quote like every other step, and <c>review.retry_task_id</c> names it. When there is no retry step, <c>review.offer</c> names another model by its product label, and the piece's <c>actions</c> list carries the matching <c>try-model-…</c> action for POST /v1/engine/runs/{id}/actions/{actionId}. <b>Live narration.</b> Two routes answer <c>text/event-stream</c> and are not listed as JSON operations, because a function-calling client built from this document would wait on them forever: POST /v1/engine/chat with any Accept other than <c>application/json</c>, and GET /v1/engine/runs/{id}/stream, which re-attaches to a drop already in flight and closes by itself after 30 minutes.
    /// </summary>
    public Drops Drops => field ??= new Drops(_rawClient, _server, _auth);

    /// <summary>
    /// Model catalogue and credit-cost estimates
    /// </summary>
    public ModelsApi ModelsApi => field ??= new ModelsApi(_rawClient, _server);

    /// <summary>
    /// Start and poll video/image generations (submit-and-poll)
    /// </summary>
    public Generation Generation => field ??= new Generation(_rawClient, _server, _auth);
}
