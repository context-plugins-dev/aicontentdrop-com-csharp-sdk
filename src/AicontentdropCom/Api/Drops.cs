using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AicontentdropCom.Core;
using AicontentdropCom.Core.Exceptions;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Request;
using AicontentdropCom.Core.Response;
using AicontentdropCom.Errors;
using AicontentdropCom.Models;
using AicontentdropCom.Requests.Drops;

namespace AicontentdropCom.Api;

/// <summary>
/// A drop is one piece of work that runs from research through concepts, a plan, generation and assembly without the caller moving it between endpoints. Available to accounts enabled for drops; every path here answers <c>404 not_found</c> on an account that is not, so an unlisted caller cannot tell the surface apart from one that does not exist. <b>One verb.</b> POST /v1/engine/chat is the only endpoint that does work: research, concepts, a storyboard, a board, a render or a scheduled post are all asked for in words, and the engine picks the phase itself. The rest read a drop or a reference, answer a question, decide a spend, act on one thing a drop made, or stop it. <b>Nothing spends without a decision.</b> A step that would charge credits is priced with a signed quote and parked until POST /v1/engine/runs/{id}/approve answers it. The quote fixes the credit ceiling and lapses after a few minutes; a lapsed quote is refused and the engine prices the step again by itself, so read the drop for the current <c>quote_id</c> rather than asking for the step a second time. Credits are charged only when a step succeeds. A request that could release a charge needs an API key with the <c>generations:create</c> scope, and one without it is answered 403 <c>INSUFFICIENT_SCOPE</c>. Starting a drop needs the Professional plan or higher (402 <c>PLAN_REQUIRED</c>), and messages and new drops are counted per account per day (429 <c>DAILY_LIMIT</c>, with <c>reset_at</c>). <c>X-Sandbox: true</c> is refused on every path here with 400 <c>SANDBOX_UNSUPPORTED</c>: opening a drop costs nothing by itself, so there is nothing to rehearse. <b>From a reference.</b> POST /v1/engine/analyze reads an image or a clip the caller has the rights to into words: the shots, the cast, the look, any lines, and a reference class. It costs no credits, is capped per account per day, needs <c>canvas:write</c> on an API key, and never returns the media (the file is deleted once it is read); GET /v1/engine/references/{id} reads the words back. An image or a clip of up to 30 seconds is answered with the words; a longer clip is answered 202 and read in the background, and GET /v1/engine/references/{id} reaches <c>ready</c>, or <c>failed</c> with <c>error_message</c>, by itself. To make something from it, send the first message to POST /v1/engine/chat with <c>brief.reference</c> set to <c>{"kind": "upload", "url": }</c>: the drop takes the reading as its first step, at no charge. A drop started while a long clip is still being read waits for that reading, and reads the clip itself if the background reading was lost. Sending the <c>facts</c> back as <c>brief.reference_facts</c> skips that step; both <c>brief.reference_class</c> and <c>brief.reference_facts</c> are dropped while reference reading is off for the account. <c>features.reference_intake</c> on GET /v1/engine/lanes says whether this account may send references. <b>Reviewed pieces.</b> Where <c>features.judge</c> is on, each finished video, image and ad carries <c>review</c>: a 0-100 score, a verdict, the reasons and the notes. A retry the review proposes is an ordinary step in <c>tasks</c>, with <c>retry_of</c> naming the step it makes again; it waits for POST /v1/engine/runs/{id}/approve with its own quote like every other step, and <c>review.retry_task_id</c> names it. When there is no retry step, <c>review.offer</c> names another model by its product label, and the piece's <c>actions</c> list carries the matching <c>try-model-…</c> action for POST /v1/engine/runs/{id}/actions/{actionId}. <b>Live narration.</b> Two routes answer <c>text/event-stream</c> and are not listed as JSON operations, because a function-calling client built from this document would wait on them forever: POST /v1/engine/chat with any Accept other than <c>application/json</c>, and GET /v1/engine/runs/{id}/stream, which re-attaches to a drop already in flight and closes by itself after 30 minutes.
/// </summary>
public sealed class Drops
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Drops(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Run one action on something a drop made
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropActionTaken"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActOnDropArtifactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Run one of the actions an artifact offers in its <c>actions</c> list on GET /v1/engine/runs/{id}: for example a <c>try-model-…</c> action, which makes a finished piece again on another model. Name the artifact; the action is worked out again from the drop as it is now, so one the drop no longer offers is refused with 409 <c>ACTION_UNAVAILABLE</c>. Nothing here charges by itself: a step that costs credits is priced first and waits for POST /v1/engine/runs/{id}/approve like every other step.
    /// </remarks>
    public Task<DropActionTaken> ActOnDropArtifact(ActOnDropArtifactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/actions/{actionId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("actionId", request.ActionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropActionTaken>(),
            ActOnDropArtifactError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read a reference into words
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReferenceReady"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyzeReferenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read an image or a clip the caller has the rights to into words: a summary, the shots, the cast, the look, any lines, and a reference class with a confidence. Send the file as multipart <c>file</c>, or JSON with a public https <c>url</c>; a video needs <c>rights</c>. Costs no credits; each account has a daily number of reference reads, and a 429 <c>analysis_cap</c> says when they start again. The media is never returned and never linked: it is held privately for this account while it is read, the file itself is deleted once it is read, and only the words are kept; GET /v1/engine/references/{id} reads them back. A file whose reading failed is held for the one free re-read a drop's own step may make, then deleted. An image, or a clip of up to 30 seconds, is read while the request waits (up to 55 seconds, or the <c>X-ACD-Reference-Wait-Ms</c> the caller sent) and answered 200 with the words; a reading that outlasts the wait is answered 202 <c>analyzing</c> and finishes on its own. A clip longer than 30 seconds is stored, answered 202 <c>analyzing</c> at once, and read in the background: GET /v1/engine/references/{id} reaches <c>ready</c>, or <c>failed</c> with <c>error_message</c>, by itself. A drop started from it in the meantime waits for that reading as its first step, and reads the clip itself if the background reading was lost; either way the day's read is the one this call took. The day's read is taken only when its reading starts, after the file is checked and stored: every refusal before that point (a gate, a 400, 413 or 415, a clip refused at its probe, a 503) uses none of the day's reads. To make something from it, send the first message to POST /v1/engine/chat with <c>brief.reference</c> set to <c>{"kind": "upload", "url": }</c>. POST /v1/engine/references is the same call. Four gates answer before any of the body is read, in this order: 403 <c>vision_unavailable</c> (reading references is not open on this account), 429 <c>analysis_cap</c> (no reads left today; looked at, not taken), 503 <c>reference_busy</c> with <c>Retry-After</c> (every intake place is taken), and 403 <c>insufficient_scope</c> (an API key without <c>canvas:write</c>, because a reference is stored on the account). Then the first bytes of a file or a link's body are checked against the type it was sent as, and a mismatch is 415 <c>unsupported_type</c>.
    /// </remarks>
    public Task<ReferenceReady> AnalyzeReference(AnalyzeReferenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/analyze"),
            [],
            [],
            [
                new HeaderParam("X-ACD-Reference-Wait-Ms", request.XAcdReferenceWaitMs),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("rights", request.Rights),
                new MultipartParam("context", request.Context)),
            JsonResponse.Create<ReferenceReady>(),
            AnalyzeReferenceError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Answer the questions a drop asked
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropRunEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnswerDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Answer the short questions a drop asked before it can plan, keyed by the question ids it gave. The answers are folded into the brief and the turn continues in the background, so this returns as soon as the drop has taken them rather than holding the request open; read the drop again, or attach to its stream, for what happens next.
    /// </remarks>
    public Task<DropRunEnvelope> AnswerDrop(AnswerDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/answer"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropRunEnvelope>(),
            AnswerDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Answer the decision a drop is waiting on
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropApproved"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApproveDropSpendError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Answer the decision a drop is waiting on. This is the ONLY endpoint that lets a drop charge credits: pass the <c>task_id</c> and <c>quote_id</c> exactly as the drop gives them in <c>pending_approval</c>, with decision <c>approve</c> to let that one step run or <c>decline</c> to cancel it. The quote fixes the credit ceiling, credits are charged only if the step succeeds, and approving the same quote twice does nothing the second time. A quote that is not the one on the step is refused, and so is one whose price has lapsed — in that case nothing is released and the engine prices the step again by itself, so read the drop for the new <c>quote_id</c>. Approving needs an API key with the <c>generations:create</c> scope.
    /// </remarks>
    public Task<DropApproved> ApproveDropSpend(ApproveDropSpendRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/approve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropApproved>(),
            ApproveDropSpendError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Say the next thing to a drop
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropTurn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AskDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Say the next thing to a drop and get its answer with everything it has made. This is the only verb the drop needs: research, concepts, a storyboard, a board, a render or a scheduled post are all asked for in words, and the engine picks the phase itself. Without a <c>run_id</c> a new drop is started from the message. Asking costs no credits; starting a drop this way needs the Professional plan or higher (402 <c>PLAN_REQUIRED</c>), every message is counted per account per day (429 <c>DAILY_LIMIT</c>), and a step that would charge stops for POST /v1/engine/runs/{id}/approve and shows up as <c>pending_approval</c>. Send <c>Accept: application/json</c> for one settled turn; the default is a stream (see the tag description). A turn that outlives the wait comes back 202 as still working and keeps going; send <c>X-ACD-Wait-Ms</c> to be answered inside your own client's timeout, then follow the drop with GET /v1/engine/runs/{id}. To start from a reference, read it first with POST /v1/engine/analyze, then send the first message with <c>brief.reference: {"kind": "upload", "url": }</c>; add <c>brief.reference_class</c> to choose the class yourself. The drop takes the reading as its first step, at no charge; sending <c>brief.reference_facts</c> (the <c>facts</c> it answered) skips that step. Both <c>brief.reference_class</c> and <c>brief.reference_facts</c> are dropped while reference reading is off for the account.
    /// </remarks>
    public Task<DropTurn> AskDrop(AskDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/chat"),
            [],
            [],
            [new HeaderParam("X-ACD-Wait-Ms", request.XAcdWaitMs), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropTurn>(),
            AskDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Store and read a reference
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReferenceReady"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateReferenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The same call as POST /v1/engine/analyze (analyzeReference), under the resource name that GET /v1/engine/references/{id} reads back. Both take the same body and give the same answers: an image or a clip the caller has the rights to, read into words at no credit cost, with the media never returned; the file itself is deleted once it is read, and only the words are kept.
    /// </remarks>
    public Task<ReferenceReady> CreateReference(CreateReferenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/references"),
            [],
            [],
            [
                new HeaderParam("X-ACD-Reference-Wait-Ms", request.XAcdReferenceWaitMs),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("rights", request.Rights),
                new MultipartParam("context", request.Context)),
            JsonResponse.Create<ReferenceReady>(),
            CreateReferenceError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a drop
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropDeleted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete one drop and its transcript. Artifacts already delivered elsewhere — a board, a finished render — are not touched. Credits already charged are not affected either; there is nothing to give back, because a step only charges once it has succeeded. A drop with a paid episode or recreation still running is refused with 409 <c>EPISODE_IN_PROGRESS</c> or <c>RECREATION_IN_PROGRESS</c>: stop it first, then delete it once that has ended.
    /// </remarks>
    public Task<DropDeleted> DeleteDrop(DeleteDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DropDeleted>(),
            DeleteDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read one drop in full
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read one drop in full: its phase and status, everything it has made keyed by kind, the decision it is waiting on if any, its board link, and its own narration of the work. Costs no credits. Call this to poll while a drop is running — the decision it is waiting on is the <c>waiting_approval</c> task in <c>tasks</c> together with its quote in <c>run.entities.quotes</c>. Each finished video, image or ad may carry <c>review</c> (a score, a verdict, reasons and notes) and, on this read only, the <c>actions</c> it offers; a retry the review proposed is a <c>waiting_approval</c> task whose <c>retry_of</c> names the step it makes again. The brief at <c>run.entities.brief.current</c> carries what a reference showed (<c>reference_class</c>, <c>reference_facts</c>) and the Director's notes the drop planned with (<c>director_notes</c>).
    /// </remarks>
    public Task<DropDetail> GetDrop(GetDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DropDetail>(),
            GetDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read what was seen in a reference
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ReferenceRead"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReferenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read what was seen in one stored reference, in words only: its kind, whether the reading is still going (<c>analyzing</c>), done (<c>ready</c>) or did not finish (<c>failed</c>, with <c>error_message</c>), the reference class with its confidence, and the facts. The media itself is never returned (the file itself is deleted once it is read, and only the words are kept), and only the account that stored it can read it. Costs no credits. After a 202 from POST /v1/engine/analyze, poll it every 5 seconds: the reading finishes in the background, a clip longer than 30 seconds included, and the status reaches <c>ready</c> or <c>failed</c> by itself.
    /// </remarks>
    public Task<ReferenceRead> GetReference(GetReferenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/references/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ReferenceRead>(),
            GetReferenceError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Steer a drop that is already working
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropRunEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InterjectDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a line to a drop that is already working, to steer the step in flight instead of waiting for it to finish. It is recorded on the transcript for the next turn to read rather than written to the drop, so it never fights the work in progress. A drop that has finished takes no more lines.
    /// </remarks>
    public Task<DropRunEnvelope> InterjectDrop(InterjectDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/interject"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropRunEnvelope>(),
            InterjectDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List the account's drops
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDropsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List the account's drops, newest first: id, title, goal, phase, status, credits charged so far and the board each one builds on. Costs no credits. Start here to pick up a drop from an earlier session.
    /// </remarks>
    public Task<DropList> ListDrops(ListDropsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs"),
            [],
            [new Param("limit", request.Limit), new Param("before", request.Before?.ToIso8601())],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DropList>(),
            ListDropsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List the recipes a drop can follow
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropLanes"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListLanesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List every recipe a drop can follow, as this account may use it today: its name, whether it is open, why not when it is closed, and the running times it serves. The same answer says whether this account may start drops at all, and which optional parts are on for it: <c>features.reference_intake</c> (POST /v1/engine/analyze answers) and <c>features.judge</c> (finished pieces are reviewed). Costs no credits and grants nothing: every write checks again.
    /// </remarks>
    public Task<DropLanes> ListLanes(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/lanes"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DropLanes>(),
            ListLanesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Read a page into a proposed brief
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropProposal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProposeDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Read one pasted product page and propose the fields a drop would start from. No drop is created and no credits move: the answer is a proposal to edit and then start from, so a wrong link leaves nothing behind. <c>confidence</c> carries a number for every field that was judged, including the ones that did not clear their threshold — a field with a number and no value means the page was read and no option won. A browser can ask for the same answer as <c>text/event-stream</c> (named events <c>live</c>, <c>proposal</c>, <c>refused</c>); without that Accept the answer is this JSON.
    /// </remarks>
    public Task<DropProposal> ProposeDrop(ProposeDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/propose"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropProposal>(),
            ProposeDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Change a drop's reference class
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropRunEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SetReferenceClassError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Change the reference class of a drop made from a reference, when the reading got it wrong. It is written on the drop's brief and steers what is planned next; the facts stay as they were read and nothing already made changes. Costs no credits. While reading references is not open on this account it answers 403 <c>vision_unavailable</c> before the body is read, and nothing changes.
    /// </remarks>
    public Task<DropRunEnvelope> SetReferenceClass(SetReferenceClassRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/reference-class"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropRunEnvelope>(),
            SetReferenceClassError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Mint a public link for a drop
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropShare"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ShareDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Turn one drop into a page anyone holding the link can read. The token is the only authorisation on that page, which is why it is not the drop's id. Idempotent on purpose: asking twice returns the same link rather than retiring the one already sent. The page itself is never indexed and never cached. The page carries what the drop made, each piece's score and the Director's notes; of a reference, only where the material came from, never the reference's class or its facts.
    /// </remarks>
    public Task<DropShare> ShareDrop(ShareDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/share"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DropShare>(),
            ShareDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start a drop
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropRunEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Open a drop: one piece of work that can carry a brief from research through concepts, a plan, generation and assembly. Give it the goal in a sentence. Starting one only opens it and costs no credits: nothing is planned until the brief is sent to POST /v1/engine/chat with this drop's <c>run_id</c>, which begins the planning. Opening a drop needs the Professional plan or higher (402 <c>PLAN_REQUIRED</c>) and is counted per account per day (429 <c>DAILY_LIMIT</c>). The drop may ask clarifying questions before it plans, and every step that would charge credits waits for POST /v1/engine/runs/{id}/approve. This endpoint takes no brief and is unchanged by the reference flow: to start from a reference, send the first message to POST /v1/engine/chat with <c>brief.reference</c> instead.
    /// </remarks>
    public Task<DropRunEnvelope> StartDrop(StartDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropRunEnvelope>(),
            StartDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop a drop
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropRunEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stop a drop and cancel everything it has not started. A step already in flight is left to finish rather than killed: it records what it made, and it is the only thing that can still charge, once and only if it succeeds. Nothing else on the drop starts after this. Stop never answers 409; when the drop is too busy to stop it answers 503 <c>STOP_BUSY</c> with nothing cancelled, and pressing Stop again a second later works.
    /// </remarks>
    public Task<DropRunEnvelope> StopDrop(StopDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/stop"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DropRunEnvelope>(),
            StopDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke a drop's public link
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropDeleted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UnshareDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revoke the public link. This deletes the address rather than a permission, so a link someone kept resolves to exactly the same answer as a token that was never minted.
    /// </remarks>
    public Task<DropDeleted> UnshareDrop(UnshareDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}/share"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DropDeleted>(),
            UnshareDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rename a drop or change its credit ceiling
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DropRunEnvelope"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDropError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Change a drop's title or its credit ceiling. <c>revision</c> is required and must be the one the drop currently carries, so two writers cannot silently overwrite each other. Raising <c>budget_credits</c> also puts back the steps the old ceiling was holding: they are priced and judged again against the new number on the next claim, which grants nothing by itself.
    /// </remarks>
    public Task<DropRunEnvelope> UpdateDrop(UpdateDropRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/engine/runs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DropRunEnvelope>(),
            UpdateDropError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
