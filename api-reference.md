# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AicontentdropComClient](src/AicontentdropCom/AicontentdropComClient.cs)

## Account

> Source: [Account](src/AicontentdropCom/Api/Account.cs)

<details>
<summary><code>Task&lt;AgentTokenClaim&gt; ClaimAgentToken(ClaimAgentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Trade the client_id and client_secret from registration for a new 24-hour read-scoped bearer token. Use this when a token expires rather than registering again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.ClaimAgentToken(new ClaimAgentTokenRequest
    {
        Body = new AgentAuthClaimRequest { ClientId = "some example string", ClientSecret = "some example string" },
    });
    // TODO: Handle 'response' of type AgentTokenClaim
}
catch (ApiException<ClaimAgentTokenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ClaimAgentTokenRequest](src/AicontentdropCom/Requests/Account/ClaimAgentTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentTokenClaim](src/AicontentdropCom/Models/AgentTokenClaim.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ClaimAgentTokenError](src/AicontentdropCom/Errors/ClaimAgentTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1MeResponse&gt; GetAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Identity, plan, and remaining credits for the account that owns the API key, plus the key's own name, scopes, and optional daily credit ceiling. The first call every integration should make — it verifies the key and tells you how much budget is available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.GetAccount();
    // TODO: Handle 'response' of type V1MeResponse
}
catch (ApiException<GetAccountError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1MeResponse](src/AicontentdropCom/Models/V1MeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GetAccountError](src/AicontentdropCom/Errors/GetAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentRegistration&gt; RegisterAgent(RegisterAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Self-registration for unattended agents (WorkOS auth.md `agent_auth`, identity type `anonymous`). Returns a client_id/client_secret and an immediately usable read-scoped bearer token. The token only raises rate limits on the public read surface — it cannot generate, spend credits, or read an account. Generation needs an `acd_live_` key created by a signed-in human.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.RegisterAgent(new RegisterAgentRequest());
    // TODO: Handle 'response' of type AgentRegistration
}
catch (ApiException<RegisterAgentError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterAgentRequest](src/AicontentdropCom/Requests/Account/RegisterAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentRegistration](src/AicontentdropCom/Models/AgentRegistration.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[RegisterAgentError](src/AicontentdropCom/Errors/RegisterAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentAuthRevokeResponse&gt; RevokeAgentToken(RevokeAgentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invalidate a read-scoped agent token immediately. Per RFC 7009, revoking an already-invalid token is a success, not an error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.RevokeAgentToken(new RevokeAgentTokenRequest
    {
        Body = new AgentAuthRevokeRequest { Token = "some example string" },
    });
    // TODO: Handle 'response' of type AgentAuthRevokeResponse
}
catch (ApiException<RevokeAgentTokenError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeAgentTokenRequest](src/AicontentdropCom/Requests/Account/RevokeAgentTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentAuthRevokeResponse](src/AicontentdropCom/Models/AgentAuthRevokeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[RevokeAgentTokenError](src/AicontentdropCom/Errors/RevokeAgentTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuthenticationApi

> Source: [AuthenticationApi](src/AicontentdropCom/Api/AuthenticationApi.cs)

<details>
<summary><code>Task&lt;SignupInitiated&gt; InitiateSignup(InitiateSignupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends the given address a sign-in link and returns 202. The account is not usable until the human clicks it — that click is what confirms the mailbox and releases the 10 free credits, and it is the one step an agent cannot perform. There is deliberately NO password parameter: an agent should never hold a user's password. An address that already has an account gets the same response, so this cannot be used to test who is registered. Rate limited to 5 per hour per IP.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthenticationApi.InitiateSignup(new InitiateSignupRequest
    {
        Body = new V1AuthRegisterRequest { Email = "person@example.com" },
    });
    // TODO: Handle 'response' of type SignupInitiated
}
catch (ApiException<InitiateSignupError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateSignupRequest](src/AicontentdropCom/Requests/AuthenticationApi/InitiateSignupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SignupInitiated](src/AicontentdropCom/Models/SignupInitiated.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[InitiateSignupError](src/AicontentdropCom/Errors/InitiateSignupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Batch

> Source: [Batch](src/AicontentdropCom/Api/Batch.cs)

<details>
<summary><code>Task&lt;V1BatchResponse&gt; RunBatch(RunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Dispatches up to 20 GET operations against the public read surface and returns their results in one envelope, so an agent acting on many items does not spend one request per item.

**Reads only.** Generation is deliberately not batchable: a partial failure in a batch of money-spending calls leaves credits nobody can account for, so each generation keeps its own request and its own `Idempotency-Key`.

**Per-item status.** An operation that fails carries its own `status` and `error`; the envelope is still 200. No API key is required for the paths it accepts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Batch.RunBatch(new RunBatchRequest
    {
        Body = new V1BatchRequest { Operations = [new Operation { Path = "some example string" }] },
    });
    // TODO: Handle 'response' of type V1BatchResponse
}
catch (ApiException<RunBatchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RunBatchRequest](src/AicontentdropCom/Requests/Batch/RunBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1BatchResponse](src/AicontentdropCom/Models/V1BatchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[RunBatchError](src/AicontentdropCom/Errors/RunBatchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Discovery

> Source: [Discovery](src/AicontentdropCom/Api/Discovery.cs)

<details>
<summary><code>Task&lt;AskResponse&gt; AskNaturalLanguage(AskNaturalLanguageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ask a natural-language question about the model catalogue or our published guides and get Schema.org-shaped JSON results. Implements the NLWeb /ask convention (github.com/microsoft/NLWeb). Read-only, no API key, keyword-routed (no LLM call), 60 requests/minute. Use it for discovery; use POST /v1/generate/video to actually generate. Set `prefer.streaming: true` (or send `Accept: text/event-stream`) for an SSE response with `start`, `result`, and `complete` events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.AskNaturalLanguage(new AskNaturalLanguageRequest
    {
        Body = new AskRequest { Query = "some example string" },
    });
    // TODO: Handle 'response' of type AskResponse
}
catch (ApiException<AskNaturalLanguageError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AskNaturalLanguageRequest](src/AicontentdropCom/Requests/Discovery/AskNaturalLanguageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AskResponse](src/AicontentdropCom/Models/AskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[AskNaturalLanguageError](src/AicontentdropCom/Errors/AskNaturalLanguageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AskResponse&gt; AskNaturalLanguageGet(AskNaturalLanguageGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Identical to POST /ask, with the question supplied as the `query` query-string parameter. Provided because some agent HTTP clients cannot send a request body on a discovery call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.AskNaturalLanguageGet(new AskNaturalLanguageGetRequest
    {
        Query = "which video models cost under 15 credits?",
    });
    // TODO: Handle 'response' of type AskResponse
}
catch (ApiException<AskNaturalLanguageGetError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AskNaturalLanguageGetRequest](src/AicontentdropCom/Requests/Discovery/AskNaturalLanguageGetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AskResponse](src/AicontentdropCom/Models/AskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[AskNaturalLanguageGetError](src/AicontentdropCom/Errors/AskNaturalLanguageGetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AgentSkillsIndex&gt; GetAgentSkillsIndex(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Agent Skills Discovery index (v0.2.0 schema): downloadable SKILL.md guides with SHA-256 digests, covering AI video prompt craft, 30-second UGC ad scripting, and AI video model selection. Artifacts live under /agent-skills/{name}.md.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.GetAgentSkillsIndex();
    // TODO: Handle 'response' of type AgentSkillsIndex
}
catch (ApiException<GetAgentSkillsIndexError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AgentSkillsIndex](src/AicontentdropCom/Models/AgentSkillsIndex.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GetAgentSkillsIndexError](src/AicontentdropCom/Errors/GetAgentSkillsIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1Response&gt; GetApiIndex(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unauthenticated index of the /v1 surface: endpoint list, authentication scheme, documentation URL, and the MCP endpoint. The starting point for an agent that only knows the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Discovery.GetApiIndex();
    // TODO: Handle 'response' of type V1Response
}
catch (ApiException<GetApiIndexError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1Response](src/AicontentdropCom/Models/V1Response.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GetApiIndexError](src/AicontentdropCom/Errors/GetApiIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Drops

> Source: [Drops](src/AicontentdropCom/Api/Drops.cs)

<details>
<summary><code>Task&lt;DropActionTaken&gt; ActOnDropArtifact(ActOnDropArtifactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Run one of the actions an artifact offers in its `actions` list on GET /v1/engine/runs/{id}: for example a `try-model-…` action, which makes a finished piece again on another model. Name the artifact; the action is worked out again from the drop as it is now, so one the drop no longer offers is refused with 409 `ACTION_UNAVAILABLE`. Nothing here charges by itself: a step that costs credits is priced first and waits for POST /v1/engine/runs/{id}/approve like every other step.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.ActOnDropArtifact(new ActOnDropArtifactRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        ActionId = "some example string",
        Body = new V1EngineRunsActionsRequest { ArtifactId = "some example string" },
    });
    // TODO: Handle 'response' of type DropActionTaken
}
catch (ApiException<ActOnDropArtifactError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActOnDropArtifactRequest](src/AicontentdropCom/Requests/Drops/ActOnDropArtifactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropActionTaken](src/AicontentdropCom/Models/DropActionTaken.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ActOnDropArtifactError](src/AicontentdropCom/Errors/ActOnDropArtifactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReferenceReady&gt; AnalyzeReference(AnalyzeReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Read an image or a clip the caller has the rights to into words: a summary, the shots, the cast, the look, any lines, and a reference class with a confidence. Send the file as multipart `file`, or JSON with a public https `url`; a video needs `rights`. Costs no credits; each account has a daily number of reference reads, and a 429 `analysis_cap` says when they start again. The media is never returned and never linked: it is held privately for this account while it is read, the file itself is deleted once it is read, and only the words are kept; GET /v1/engine/references/{id} reads them back. A file whose reading failed is held for the one free re-read a drop's own step may make, then deleted. An image, or a clip of up to 30 seconds, is read while the request waits (up to 55 seconds, or the `X-ACD-Reference-Wait-Ms` the caller sent) and answered 200 with the words; a reading that outlasts the wait is answered 202 `analyzing` and finishes on its own. A clip longer than 30 seconds is stored, answered 202 `analyzing` at once, and read in the background: GET /v1/engine/references/{id} reaches `ready`, or `failed` with `error_message`, by itself. A drop started from it in the meantime waits for that reading as its first step, and reads the clip itself if the background reading was lost; either way the day's read is the one this call took. The day's read is taken only when its reading starts, after the file is checked and stored: every refusal before that point (a gate, a 400, 413 or 415, a clip refused at its probe, a 503) uses none of the day's reads. To make something from it, send the first message to POST /v1/engine/chat with `brief.reference` set to `{"kind": "upload", "url": }`. POST /v1/engine/references is the same call. Four gates answer before any of the body is read, in this order: 403 `vision_unavailable` (reading references is not open on this account), 429 `analysis_cap` (no reads left today; looked at, not taken), 503 `reference_busy` with `Retry-After` (every intake place is taken), and 403 `insufficient_scope` (an API key without `canvas:write`, because a reference is stored on the account). Then the first bytes of a file or a link's body are checked against the type it was sent as, and a mismatch is 415 `unsupported_type`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.AnalyzeReference(new AnalyzeReferenceRequest
    {
        XAcdReferenceWaitMs = 25000,
        File = Array.Empty<byte>(),
        Rights = "{\"basis\":\"own_work\",\"confirmed\":true}",
    });
    // TODO: Handle 'response' of type ReferenceReady
}
catch (ApiException<AnalyzeReferenceError> ex)
{
    if (ex.Error.TryGetV1EngineAnalyzeResponse(out var error))
    {
        // TODO: Handle 'error' of type V1EngineAnalyzeResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyzeReferenceRequest](src/AicontentdropCom/Requests/Drops/AnalyzeReferenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReferenceReady](src/AicontentdropCom/Models/ReferenceReady.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[AnalyzeReferenceError](src/AicontentdropCom/Errors/AnalyzeReferenceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropRunEnvelope&gt; AnswerDrop(AnswerDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Answer the short questions a drop asked before it can plan, keyed by the question ids it gave. The answers are folded into the brief and the turn continues in the background, so this returns as soon as the drop has taken them rather than holding the request open; read the drop again, or attach to its stream, for what happens next.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.AnswerDrop(new AnswerDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new V1EngineRunsAnswerRequest
        {
            Answers = new Dictionary<string, string> { ["key"] = "some example string" },
        },
    });
    // TODO: Handle 'response' of type DropRunEnvelope
}
catch (ApiException<AnswerDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnswerDropRequest](src/AicontentdropCom/Requests/Drops/AnswerDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropRunEnvelope](src/AicontentdropCom/Models/DropRunEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[AnswerDropError](src/AicontentdropCom/Errors/AnswerDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropApproved&gt; ApproveDropSpend(ApproveDropSpendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Answer the decision a drop is waiting on. This is the ONLY endpoint that lets a drop charge credits: pass the `task_id` and `quote_id` exactly as the drop gives them in `pending_approval`, with decision `approve` to let that one step run or `decline` to cancel it. The quote fixes the credit ceiling, credits are charged only if the step succeeds, and approving the same quote twice does nothing the second time. A quote that is not the one on the step is refused, and so is one whose price has lapsed — in that case nothing is released and the engine prices the step again by itself, so read the drop for the new `quote_id`. Approving needs an API key with the `generations:create` scope.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.ApproveDropSpend(new ApproveDropSpendRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new V1EngineRunsApproveRequest
        {
            TaskId = Guid.Parse("00000000-0000-0000-0000-000000000000"),
            QuoteId = "some example string",
        },
    });
    // TODO: Handle 'response' of type DropApproved
}
catch (ApiException<ApproveDropSpendError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApproveDropSpendRequest](src/AicontentdropCom/Requests/Drops/ApproveDropSpendRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropApproved](src/AicontentdropCom/Models/DropApproved.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ApproveDropSpendError](src/AicontentdropCom/Errors/ApproveDropSpendError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropTurn&gt; AskDrop(AskDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Say the next thing to a drop and get its answer with everything it has made. This is the only verb the drop needs: research, concepts, a storyboard, a board, a render or a scheduled post are all asked for in words, and the engine picks the phase itself. Without a `run_id` a new drop is started from the message. Asking costs no credits; starting a drop this way needs the Professional plan or higher (402 `PLAN_REQUIRED`), every message is counted per account per day (429 `DAILY_LIMIT`), and a step that would charge stops for POST /v1/engine/runs/{id}/approve and shows up as `pending_approval`. Send `Accept: application/json` for one settled turn; the default is a stream (see the tag description). A turn that outlives the wait comes back 202 as still working and keeps going; send `X-ACD-Wait-Ms` to be answered inside your own client's timeout, then follow the drop with GET /v1/engine/runs/{id}. To start from a reference, read it first with POST /v1/engine/analyze, then send the first message with `brief.reference: {"kind": "upload", "url": }`; add `brief.reference_class` to choose the class yourself. The drop takes the reading as its first step, at no charge; sending `brief.reference_facts` (the `facts` it answered) skips that step. Both `brief.reference_class` and `brief.reference_facts` are dropped while reference reading is off for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.AskDrop(new AskDropRequest
    {
        XAcdWaitMs = 40000,
        Body = new V1EngineChatRequest { Message = "some example string" },
    });
    // TODO: Handle 'response' of type DropTurn
}
catch (ApiException<AskDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AskDropRequest](src/AicontentdropCom/Requests/Drops/AskDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropTurn](src/AicontentdropCom/Models/DropTurn.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[AskDropError](src/AicontentdropCom/Errors/AskDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReferenceReady&gt; CreateReference(CreateReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The same call as POST /v1/engine/analyze (analyzeReference), under the resource name that GET /v1/engine/references/{id} reads back. Both take the same body and give the same answers: an image or a clip the caller has the rights to, read into words at no credit cost, with the media never returned; the file itself is deleted once it is read, and only the words are kept.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.CreateReference(new CreateReferenceRequest
    {
        XAcdReferenceWaitMs = 25000,
        File = Array.Empty<byte>(),
        Rights = "{\"basis\":\"own_work\",\"confirmed\":true}",
    });
    // TODO: Handle 'response' of type ReferenceReady
}
catch (ApiException<CreateReferenceError> ex)
{
    if (ex.Error.TryGetV1EngineReferencesResponse(out var error))
    {
        // TODO: Handle 'error' of type V1EngineReferencesResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReferenceRequest](src/AicontentdropCom/Requests/Drops/CreateReferenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReferenceReady](src/AicontentdropCom/Models/ReferenceReady.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[CreateReferenceError](src/AicontentdropCom/Errors/CreateReferenceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropDeleted&gt; DeleteDrop(DeleteDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete one drop and its transcript. Artifacts already delivered elsewhere — a board, a finished render — are not touched. Credits already charged are not affected either; there is nothing to give back, because a step only charges once it has succeeded. A drop with a paid episode or recreation still running is refused with 409 `EPISODE_IN_PROGRESS` or `RECREATION_IN_PROGRESS`: stop it first, then delete it once that has ended.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.DeleteDrop(new DeleteDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DropDeleted
}
catch (ApiException<DeleteDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDropRequest](src/AicontentdropCom/Requests/Drops/DeleteDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropDeleted](src/AicontentdropCom/Models/DropDeleted.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[DeleteDropError](src/AicontentdropCom/Errors/DeleteDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropDetail&gt; GetDrop(GetDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Read one drop in full: its phase and status, everything it has made keyed by kind, the decision it is waiting on if any, its board link, and its own narration of the work. Costs no credits. Call this to poll while a drop is running — the decision it is waiting on is the `waiting_approval` task in `tasks` together with its quote in `run.entities.quotes`. Each finished video, image or ad may carry `review` (a score, a verdict, reasons and notes) and, on this read only, the `actions` it offers; a retry the review proposed is a `waiting_approval` task whose `retry_of` names the step it makes again. The brief at `run.entities.brief.current` carries what a reference showed (`reference_class`, `reference_facts`) and the Director's notes the drop planned with (`director_notes`).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.GetDrop(new GetDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DropDetail
}
catch (ApiException<GetDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDropRequest](src/AicontentdropCom/Requests/Drops/GetDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropDetail](src/AicontentdropCom/Models/DropDetail.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GetDropError](src/AicontentdropCom/Errors/GetDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReferenceRead&gt; GetReference(GetReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Read what was seen in one stored reference, in words only: its kind, whether the reading is still going (`analyzing`), done (`ready`) or did not finish (`failed`, with `error_message`), the reference class with its confidence, and the facts. The media itself is never returned (the file itself is deleted once it is read, and only the words are kept), and only the account that stored it can read it. Costs no credits. After a 202 from POST /v1/engine/analyze, poll it every 5 seconds: the reading finishes in the background, a clip longer than 30 seconds included, and the status reaches `ready` or `failed` by itself.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.GetReference(new GetReferenceRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type ReferenceRead
}
catch (ApiException<GetReferenceError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReferenceRequest](src/AicontentdropCom/Requests/Drops/GetReferenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReferenceRead](src/AicontentdropCom/Models/ReferenceRead.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GetReferenceError](src/AicontentdropCom/Errors/GetReferenceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropRunEnvelope&gt; InterjectDrop(InterjectDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a line to a drop that is already working, to steer the step in flight instead of waiting for it to finish. It is recorded on the transcript for the next turn to read rather than written to the drop, so it never fights the work in progress. A drop that has finished takes no more lines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.InterjectDrop(new InterjectDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new V1EngineRunsInterjectRequest { Text = "some example string" },
    });
    // TODO: Handle 'response' of type DropRunEnvelope
}
catch (ApiException<InterjectDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InterjectDropRequest](src/AicontentdropCom/Requests/Drops/InterjectDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropRunEnvelope](src/AicontentdropCom/Models/DropRunEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[InterjectDropError](src/AicontentdropCom/Errors/InterjectDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropList&gt; ListDrops(ListDropsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the account's drops, newest first: id, title, goal, phase, status, credits charged so far and the board each one builds on. Costs no credits. Start here to pick up a drop from an earlier session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.ListDrops(new ListDropsRequest());
    // TODO: Handle 'response' of type DropList
}
catch (ApiException<ListDropsError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDropsRequest](src/AicontentdropCom/Requests/Drops/ListDropsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropList](src/AicontentdropCom/Models/DropList.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ListDropsError](src/AicontentdropCom/Errors/ListDropsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropLanes&gt; ListLanes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List every recipe a drop can follow, as this account may use it today: its name, whether it is open, why not when it is closed, and the running times it serves. The same answer says whether this account may start drops at all, and which optional parts are on for it: `features.reference_intake` (POST /v1/engine/analyze answers) and `features.judge` (finished pieces are reviewed). Costs no credits and grants nothing: every write checks again.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.ListLanes();
    // TODO: Handle 'response' of type DropLanes
}
catch (ApiException<ListLanesError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropLanes](src/AicontentdropCom/Models/DropLanes.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ListLanesError](src/AicontentdropCom/Errors/ListLanesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropProposal&gt; ProposeDrop(ProposeDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Read one pasted product page and propose the fields a drop would start from. No drop is created and no credits move: the answer is a proposal to edit and then start from, so a wrong link leaves nothing behind. `confidence` carries a number for every field that was judged, including the ones that did not clear their threshold — a field with a number and no value means the page was read and no option won. A browser can ask for the same answer as `text/event-stream` (named events `live`, `proposal`, `refused`); without that Accept the answer is this JSON.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.ProposeDrop(new ProposeDropRequest
    {
        Body = new V1EngineRunsProposeRequest { Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type DropProposal
}
catch (ApiException<ProposeDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProposeDropRequest](src/AicontentdropCom/Requests/Drops/ProposeDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropProposal](src/AicontentdropCom/Models/DropProposal.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ProposeDropError](src/AicontentdropCom/Errors/ProposeDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropRunEnvelope&gt; SetReferenceClass(SetReferenceClassRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Change the reference class of a drop made from a reference, when the reading got it wrong. It is written on the drop's brief and steers what is planned next; the facts stay as they were read and nothing already made changes. Costs no credits. While reading references is not open on this account it answers 403 `vision_unavailable` before the body is read, and nothing changes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.SetReferenceClass(new SetReferenceClassRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new V1EngineRunsReferenceClassRequest { ReferenceClass = ReferenceClass.CelAnime },
    });
    // TODO: Handle 'response' of type DropRunEnvelope
}
catch (ApiException<SetReferenceClassError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetReferenceClassRequest](src/AicontentdropCom/Requests/Drops/SetReferenceClassRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropRunEnvelope](src/AicontentdropCom/Models/DropRunEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[SetReferenceClassError](src/AicontentdropCom/Errors/SetReferenceClassError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropShare&gt; ShareDrop(ShareDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Turn one drop into a page anyone holding the link can read. The token is the only authorisation on that page, which is why it is not the drop's id. Idempotent on purpose: asking twice returns the same link rather than retiring the one already sent. The page itself is never indexed and never cached. The page carries what the drop made, each piece's score and the Director's notes; of a reference, only where the material came from, never the reference's class or its facts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.ShareDrop(new ShareDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DropShare
}
catch (ApiException<ShareDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ShareDropRequest](src/AicontentdropCom/Requests/Drops/ShareDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropShare](src/AicontentdropCom/Models/DropShare.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ShareDropError](src/AicontentdropCom/Errors/ShareDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropRunEnvelope&gt; StartDrop(StartDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Open a drop: one piece of work that can carry a brief from research through concepts, a plan, generation and assembly. Give it the goal in a sentence. Starting one only opens it and costs no credits: nothing is planned until the brief is sent to POST /v1/engine/chat with this drop's `run_id`, which begins the planning. Opening a drop needs the Professional plan or higher (402 `PLAN_REQUIRED`) and is counted per account per day (429 `DAILY_LIMIT`). The drop may ask clarifying questions before it plans, and every step that would charge credits waits for POST /v1/engine/runs/{id}/approve. This endpoint takes no brief and is unchanged by the reference flow: to start from a reference, send the first message to POST /v1/engine/chat with `brief.reference` instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.StartDrop(new StartDropRequest
    {
        Body = new V1EngineRunsRequest { Goal = "some example string" },
    });
    // TODO: Handle 'response' of type DropRunEnvelope
}
catch (ApiException<StartDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDropRequest](src/AicontentdropCom/Requests/Drops/StartDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropRunEnvelope](src/AicontentdropCom/Models/DropRunEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[StartDropError](src/AicontentdropCom/Errors/StartDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropRunEnvelope&gt; StopDrop(StopDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stop a drop and cancel everything it has not started. A step already in flight is left to finish rather than killed: it records what it made, and it is the only thing that can still charge, once and only if it succeeds. Nothing else on the drop starts after this. Stop never answers 409; when the drop is too busy to stop it answers 503 `STOP_BUSY` with nothing cancelled, and pressing Stop again a second later works.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.StopDrop(new StopDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DropRunEnvelope
}
catch (ApiException<StopDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDropRequest](src/AicontentdropCom/Requests/Drops/StopDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropRunEnvelope](src/AicontentdropCom/Models/DropRunEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[StopDropError](src/AicontentdropCom/Errors/StopDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropDeleted&gt; UnshareDrop(UnshareDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revoke the public link. This deletes the address rather than a permission, so a link someone kept resolves to exactly the same answer as a token that was never minted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.UnshareDrop(new UnshareDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
    });
    // TODO: Handle 'response' of type DropDeleted
}
catch (ApiException<UnshareDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnshareDropRequest](src/AicontentdropCom/Requests/Drops/UnshareDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropDeleted](src/AicontentdropCom/Models/DropDeleted.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[UnshareDropError](src/AicontentdropCom/Errors/UnshareDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DropRunEnvelope&gt; UpdateDrop(UpdateDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Change a drop's title or its credit ceiling. `revision` is required and must be the one the drop currently carries, so two writers cannot silently overwrite each other. Raising `budget_credits` also puts back the steps the old ceiling was holding: they are priced and judged again against the new number on the next claim, which grants nothing by itself.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Drops.UpdateDrop(new UpdateDropRequest
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000000"),
        Body = new V1EngineRunsRequestUpdateDrop { Revision = 1 },
    });
    // TODO: Handle 'response' of type DropRunEnvelope
}
catch (ApiException<UpdateDropError> ex)
{
    if (ex.Error.TryGetDropError(out var error))
    {
        // TODO: Handle 'error' of type DropError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDropRequest](src/AicontentdropCom/Requests/Drops/UpdateDropRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DropRunEnvelope](src/AicontentdropCom/Models/DropRunEnvelope.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[UpdateDropError](src/AicontentdropCom/Errors/UpdateDropError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ModelsApi

> Source: [ModelsApi](src/AicontentdropCom/Api/ModelsApi.cs)

<details>
<summary><code>Task&lt;V1ModelsCostResponseEstimateCostBatch&gt; EstimateCostBatch(EstimateCostBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Quote up to 50 model/quantity pairs in one request. Read-only — it never starts a generation. An agent planning a batch would otherwise loop the single-model endpoint and spend its rate-limit budget on arithmetic. A bad line returns a per-item error instead of failing the whole batch.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelsApi.EstimateCostBatch(new EstimateCostBatchRequest
    {
        Body = new V1ModelsCostRequest { Items = [new Item { ModelId = "some example string" }] },
    });
    // TODO: Handle 'response' of type V1ModelsCostResponseEstimateCostBatch
}
catch (ApiException<EstimateCostBatchError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EstimateCostBatchRequest](src/AicontentdropCom/Requests/ModelsApi/EstimateCostBatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1ModelsCostResponseEstimateCostBatch](src/AicontentdropCom/Models/V1ModelsCostResponseEstimateCostBatch.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[EstimateCostBatchError](src/AicontentdropCom/Errors/EstimateCostBatchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1ModelsCostResponse&gt; EstimateModelCost(EstimateModelCostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Quote the credit cost of one or more generations with a model before committing. Dashed IDs are normalized to underscores. No API key required; sending one is accepted and simply identifies the caller.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelsApi.EstimateModelCost(new EstimateModelCostRequest { Id = "kling_3_0" });
    // TODO: Handle 'response' of type V1ModelsCostResponse
}
catch (ApiException<EstimateModelCostError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EstimateModelCostRequest](src/AicontentdropCom/Requests/ModelsApi/EstimateModelCostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1ModelsCostResponse](src/AicontentdropCom/Models/V1ModelsCostResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[EstimateModelCostError](src/AicontentdropCom/Errors/EstimateModelCostError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1ModelsResponse&gt; ListModels(ListModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every generation model available on the platform with its flat per-generation credit cost. Model IDs use underscores (e.g. `kling_3_0`, `veo_3_fast`); dashed forms are accepted everywhere and normalized. No API key required; sending one is accepted and simply identifies the caller.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelsApi.ListModels(new ListModelsRequest());
    // TODO: Handle 'response' of type V1ModelsResponse
}
catch (ApiException<ListModelsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListModelsRequest](src/AicontentdropCom/Requests/ModelsApi/ListModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1ModelsResponse](src/AicontentdropCom/Models/V1ModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ListModelsError](src/AicontentdropCom/Errors/ListModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Plans&gt; ListPlans(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Subscription plans with their monthly price and credit allocation, the one-time top-up packs, and the free tier, derived from the same constants checkout bills against. No API key required. Use this instead of scraping the pricing page, and /v1/models for what a credit buys on each model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ModelsApi.ListPlans();
    // TODO: Handle 'response' of type Plans
}
catch (ApiException<ListPlansError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Plans](src/AicontentdropCom/Models/Plans.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ListPlansError](src/AicontentdropCom/Errors/ListPlansError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Generation

> Source: [Generation](src/AicontentdropCom/Api/Generation.cs)

<details>
<summary><code>Task&lt;GenerationAccepted&gt; GenerateImage(GenerateImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates an image. Same authentication, billing, and error conventions as video generation. Model IDs come from GET /v1/models?type=image.

**Async contract:** returns 202 with a `Location` header pointing at the poll URL; poll every ~5 seconds until `status` is `completed` or `failed`. **Idempotency:** send `Idempotency-Key` so a retry cannot double-charge. **Sandbox:** send `X-Sandbox: true` to rehearse without spending credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Generation.GenerateImage(new GenerateImageRequest
    {
        XSandbox = XSandbox.True,
        IdempotencyKey = "9f1c2b7e-0f2a-4e0b-9a1e-3c9f5d2b7a10",
        Body = new V1GenerateImageRequest { Prompt = "some example string" },
    });
    // TODO: Handle 'response' of type GenerationAccepted
}
catch (ApiException<GenerateImageError> ex)
{
    if (ex.Error.TryGetGenerationError(out var error))
    {
        // TODO: Handle 'error' of type GenerationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateImageRequest](src/AicontentdropCom/Requests/Generation/GenerateImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenerationAccepted](src/AicontentdropCom/Models/GenerationAccepted.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GenerateImageError](src/AicontentdropCom/Errors/GenerateImageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GenerationAccepted&gt; GenerateVideo(GenerateVideoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a video generation and returns immediately with status `generating`. Poll GET /v1/videos/{id} (every ~5 seconds) until status is `completed` (video_url populated) or `failed`. Credits are deducted only on success. This endpoint shares its implementation with the website, so safety checks, model fallback, and credit accounting are identical; its error shape is `{"error": ""}`.

**Async contract:** returns 202 with a `Location` header pointing at the poll URL; poll every ~5 seconds until `status` is `completed` or `failed`. **Idempotency:** send `Idempotency-Key` so a retry cannot double-charge. **Sandbox:** send `X-Sandbox: true` to rehearse without spending credits.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Generation.GenerateVideo(new GenerateVideoRequest
    {
        XSandbox = XSandbox.True,
        IdempotencyKey = "9f1c2b7e-0f2a-4e0b-9a1e-3c9f5d2b7a10",
        Body = new V1GenerateVideoRequest { Prompt = "some example string" },
    });
    // TODO: Handle 'response' of type GenerationAccepted
}
catch (ApiException<GenerateVideoError> ex)
{
    if (ex.Error.TryGetGenerationError(out var error))
    {
        // TODO: Handle 'error' of type GenerationError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateVideoRequest](src/AicontentdropCom/Requests/Generation/GenerateVideoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GenerationAccepted](src/AicontentdropCom/Models/GenerationAccepted.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GenerateVideoError](src/AicontentdropCom/Errors/GenerateVideoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Video&gt; GetVideo(GetVideoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The polling half of submit-and-poll. status moves generating → completed (video_url populated) or → failed (error_message populated). Videos owned by other accounts read as 404.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Generation.GetVideo(new GetVideoRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Video
}
catch (ApiException<GetVideoError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVideoRequest](src/AicontentdropCom/Requests/Generation/GetVideoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Video](src/AicontentdropCom/Models/Video.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[GetVideoError](src/AicontentdropCom/Errors/GetVideoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1VideosResponse&gt; ListVideos(ListVideosRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Recent video generations for the account, newest first. Page by following `next_cursor` until it is null.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Generation.ListVideos(new ListVideosRequest());
    // TODO: Handle 'response' of type V1VideosResponse
}
catch (ApiException<ListVideosError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVideosRequest](src/AicontentdropCom/Requests/Generation/ListVideosRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1VideosResponse](src/AicontentdropCom/Models/V1VideosResponse.cs)</code>

**OnError**: <code>[ApiException](src/AicontentdropCom/Core/Exceptions/ApiException.cs)&lt;[ListVideosError](src/AicontentdropCom/Errors/ListVideosError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

