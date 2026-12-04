<!-- Generated file — do not edit; regenerated with the SDK. -->

# Drops — operations

Accessor: `client.Drops` · Source: `src/AicontentdropCom/Api/Drops.cs` · 19 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActOnDropArtifact

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ActOnDropArtifact(ActOnDropArtifactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ActionId`, `Body`
- **Returns**: `DropActionTaken`
- **Error**: `ApiException<ActOnDropArtifactError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 403, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActOnDropArtifactRequest` | `src/AicontentdropCom/Requests/Drops/ActOnDropArtifactRequest.cs` |
| `V1EngineRunsActionsRequest` | `src/AicontentdropCom/Models/V1EngineRunsActionsRequest.cs` |
| `DropActionTaken` | `src/AicontentdropCom/Models/DropActionTaken.cs` |
| `ActOnDropArtifactError` | `src/AicontentdropCom/Errors/ActOnDropArtifactError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### AnalyzeReference

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `AnalyzeReference(AnalyzeReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `File`
- **Returns**: `ReferenceReady`
- **Error**: `ApiException<AnalyzeReferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV1EngineAnalyzeResponse([NotNullWhen(true)] out V1EngineAnalyzeResponse? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value)` [403, 408, 413, 415, 503] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetV1EngineAnalyzeResponseAnalyzeReference([NotNullWhen(true)] out V1EngineAnalyzeResponseAnalyzeReference? value)` [429] · `TryGetDropError([NotNullWhen(true)] out DropError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyzeReferenceRequest` | `src/AicontentdropCom/Requests/Drops/AnalyzeReferenceRequest.cs` |
| `ReferenceReady` | `src/AicontentdropCom/Models/ReferenceReady.cs` |
| `AnalyzeReferenceError` | `src/AicontentdropCom/Errors/AnalyzeReferenceError.cs` |
| `V1EngineAnalyzeResponse` | `src/AicontentdropCom/Models/AnyOf/V1EngineAnalyzeResponse.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `ReferenceError` | `src/AicontentdropCom/Models/ReferenceError.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |
| `V1EngineAnalyzeResponseAnalyzeReference` | `src/AicontentdropCom/Models/AnyOf/V1EngineAnalyzeResponseAnalyzeReference.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |

### AnswerDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `AnswerDrop(AnswerDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `DropRunEnvelope`
- **Error**: `ApiException<AnswerDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 403, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnswerDropRequest` | `src/AicontentdropCom/Requests/Drops/AnswerDropRequest.cs` |
| `V1EngineRunsAnswerRequest` | `src/AicontentdropCom/Models/V1EngineRunsAnswerRequest.cs` |
| `DropRunEnvelope` | `src/AicontentdropCom/Models/DropRunEnvelope.cs` |
| `AnswerDropError` | `src/AicontentdropCom/Errors/AnswerDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### ApproveDropSpend

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ApproveDropSpend(ApproveDropSpendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `DropApproved`
- **Error**: `ApiException<ApproveDropSpendError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 403, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApproveDropSpendRequest` | `src/AicontentdropCom/Requests/Drops/ApproveDropSpendRequest.cs` |
| `V1EngineRunsApproveRequest` | `src/AicontentdropCom/Models/V1EngineRunsApproveRequest.cs` |
| `DropApproved` | `src/AicontentdropCom/Models/DropApproved.cs` |
| `ApproveDropSpendError` | `src/AicontentdropCom/Errors/ApproveDropSpendError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### AskDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `AskDrop(AskDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DropTurn`
- **Error**: `ApiException<AskDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 402, 403, 409, 500, 503] · `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetV1EngineChatResponse([NotNullWhen(true)] out V1EngineChatResponse? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AskDropRequest` | `src/AicontentdropCom/Requests/Drops/AskDropRequest.cs` |
| `V1EngineChatRequest` | `src/AicontentdropCom/Models/V1EngineChatRequest.cs` |
| `DropTurn` | `src/AicontentdropCom/Models/DropTurn.cs` |
| `AskDropError` | `src/AicontentdropCom/Errors/AskDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |
| `V1EngineChatResponse` | `src/AicontentdropCom/Models/AnyOf/V1EngineChatResponse.cs` |

### CreateReference

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CreateReference(CreateReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `File`
- **Returns**: `ReferenceReady`
- **Error**: `ApiException<CreateReferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV1EngineReferencesResponse([NotNullWhen(true)] out V1EngineReferencesResponse? value)` [400] · `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value)` [403, 408, 413, 415, 503] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetV1EngineReferencesResponseCreateReference([NotNullWhen(true)] out V1EngineReferencesResponseCreateReference? value)` [429] · `TryGetDropError([NotNullWhen(true)] out DropError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReferenceRequest` | `src/AicontentdropCom/Requests/Drops/CreateReferenceRequest.cs` |
| `ReferenceReady` | `src/AicontentdropCom/Models/ReferenceReady.cs` |
| `CreateReferenceError` | `src/AicontentdropCom/Errors/CreateReferenceError.cs` |
| `V1EngineReferencesResponse` | `src/AicontentdropCom/Models/AnyOf/V1EngineReferencesResponse.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `ReferenceError` | `src/AicontentdropCom/Models/ReferenceError.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |
| `V1EngineReferencesResponseCreateReference` | `src/AicontentdropCom/Models/AnyOf/V1EngineReferencesResponseCreateReference.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |

### DeleteDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `DeleteDrop(DeleteDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DropDeleted`
- **Error**: `ApiException<DeleteDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDropRequest` | `src/AicontentdropCom/Requests/Drops/DeleteDropRequest.cs` |
| `DropDeleted` | `src/AicontentdropCom/Models/DropDeleted.cs` |
| `DeleteDropError` | `src/AicontentdropCom/Errors/DeleteDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### GetDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetDrop(GetDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DropDetail`
- **Error**: `ApiException<GetDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDropRequest` | `src/AicontentdropCom/Requests/Drops/GetDropRequest.cs` |
| `DropDetail` | `src/AicontentdropCom/Models/DropDetail.cs` |
| `GetDropError` | `src/AicontentdropCom/Errors/GetDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### GetReference

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetReference(GetReferenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ReferenceRead`
- **Error**: `ApiException<GetReferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReferenceRequest` | `src/AicontentdropCom/Requests/Drops/GetReferenceRequest.cs` |
| `ReferenceRead` | `src/AicontentdropCom/Models/ReferenceRead.cs` |
| `GetReferenceError` | `src/AicontentdropCom/Errors/GetReferenceError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### InterjectDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `InterjectDrop(InterjectDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `DropRunEnvelope`
- **Error**: `ApiException<InterjectDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 403, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InterjectDropRequest` | `src/AicontentdropCom/Requests/Drops/InterjectDropRequest.cs` |
| `V1EngineRunsInterjectRequest` | `src/AicontentdropCom/Models/V1EngineRunsInterjectRequest.cs` |
| `DropRunEnvelope` | `src/AicontentdropCom/Models/DropRunEnvelope.cs` |
| `InterjectDropError` | `src/AicontentdropCom/Errors/InterjectDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### ListDrops

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListDrops(ListDropsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `before` ← `Before`
- **Returns**: `DropList`
- **Error**: `ApiException<ListDropsError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDropsRequest` | `src/AicontentdropCom/Requests/Drops/ListDropsRequest.cs` |
| `DropList` | `src/AicontentdropCom/Models/DropList.cs` |
| `ListDropsError` | `src/AicontentdropCom/Errors/ListDropsError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### ListLanes

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListLanes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DropLanes`
- **Error**: `ApiException<ListLanesError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DropLanes` | `src/AicontentdropCom/Models/DropLanes.cs` |
| `ListLanesError` | `src/AicontentdropCom/Errors/ListLanesError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### ProposeDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ProposeDrop(ProposeDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DropProposal`
- **Error**: `ApiException<ProposeDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 422, 500, 503] · `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetV1EngineRunsProposeResponse([NotNullWhen(true)] out V1EngineRunsProposeResponse? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProposeDropRequest` | `src/AicontentdropCom/Requests/Drops/ProposeDropRequest.cs` |
| `V1EngineRunsProposeRequest` | `src/AicontentdropCom/Models/V1EngineRunsProposeRequest.cs` |
| `DropProposal` | `src/AicontentdropCom/Models/DropProposal.cs` |
| `ProposeDropError` | `src/AicontentdropCom/Errors/ProposeDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |
| `V1EngineRunsProposeResponse` | `src/AicontentdropCom/Models/AnyOf/V1EngineRunsProposeResponse.cs` |

### SetReferenceClass

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SetReferenceClass(SetReferenceClassRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `DropRunEnvelope`
- **Error**: `ApiException<SetReferenceClassError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value)` [403] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetReferenceClassRequest` | `src/AicontentdropCom/Requests/Drops/SetReferenceClassRequest.cs` |
| `V1EngineRunsReferenceClassRequest` | `src/AicontentdropCom/Models/V1EngineRunsReferenceClassRequest.cs` |
| `DropRunEnvelope` | `src/AicontentdropCom/Models/DropRunEnvelope.cs` |
| `SetReferenceClassError` | `src/AicontentdropCom/Errors/SetReferenceClassError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `ReferenceError` | `src/AicontentdropCom/Models/ReferenceError.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### ShareDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ShareDrop(ShareDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DropShare`
- **Error**: `ApiException<ShareDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ShareDropRequest` | `src/AicontentdropCom/Requests/Drops/ShareDropRequest.cs` |
| `DropShare` | `src/AicontentdropCom/Models/DropShare.cs` |
| `ShareDropError` | `src/AicontentdropCom/Errors/ShareDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### StartDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `StartDrop(StartDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `DropRunEnvelope`
- **Error**: `ApiException<StartDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 402, 403, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetV1EngineRunsResponse([NotNullWhen(true)] out V1EngineRunsResponse? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDropRequest` | `src/AicontentdropCom/Requests/Drops/StartDropRequest.cs` |
| `V1EngineRunsRequest` | `src/AicontentdropCom/Models/V1EngineRunsRequest.cs` |
| `DropRunEnvelope` | `src/AicontentdropCom/Models/DropRunEnvelope.cs` |
| `StartDropError` | `src/AicontentdropCom/Errors/StartDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |
| `V1EngineRunsResponse` | `src/AicontentdropCom/Models/AnyOf/V1EngineRunsResponse.cs` |

### StopDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `StopDrop(StopDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DropRunEnvelope`
- **Error**: `ApiException<StopDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500, 503] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDropRequest` | `src/AicontentdropCom/Requests/Drops/StopDropRequest.cs` |
| `DropRunEnvelope` | `src/AicontentdropCom/Models/DropRunEnvelope.cs` |
| `StopDropError` | `src/AicontentdropCom/Errors/StopDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### UnshareDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `UnshareDrop(UnshareDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DropDeleted`
- **Error**: `ApiException<UnshareDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnshareDropRequest` | `src/AicontentdropCom/Requests/Drops/UnshareDropRequest.cs` |
| `DropDeleted` | `src/AicontentdropCom/Models/DropDeleted.cs` |
| `UnshareDropError` | `src/AicontentdropCom/Errors/UnshareDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

### UpdateDrop

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `UpdateDrop(UpdateDropRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `DropRunEnvelope`
- **Error**: `ApiException<UpdateDropError>` — **Case A (typed)**
- **Error accessors**: `TryGetDropError([NotNullWhen(true)] out DropError? value)` [400, 403, 409, 500] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429] · `TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDropRequest` | `src/AicontentdropCom/Requests/Drops/UpdateDropRequest.cs` |
| `V1EngineRunsRequestUpdateDrop` | `src/AicontentdropCom/Models/V1EngineRunsRequestUpdateDrop.cs` |
| `DropRunEnvelope` | `src/AicontentdropCom/Models/DropRunEnvelope.cs` |
| `UpdateDropError` | `src/AicontentdropCom/Errors/UpdateDropError.cs` |
| `DropError` | `src/AicontentdropCom/Models/DropError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |
| `DropNotFound` | `src/AicontentdropCom/Models/AnyOf/DropNotFound.cs` |

