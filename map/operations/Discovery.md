<!-- Generated file — do not edit; regenerated with the SDK. -->

# Discovery — operations

Accessor: `client.Discovery` · Source: `src/AicontentdropCom/Api/Discovery.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AskNaturalLanguage

- **Signature**: `AskNaturalLanguage(AskNaturalLanguageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AskResponse`
- **Error**: `ApiException<AskNaturalLanguageError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AskNaturalLanguageRequest` | `src/AicontentdropCom/Requests/Discovery/AskNaturalLanguageRequest.cs` |
| `AskRequest` | `src/AicontentdropCom/Models/AskRequest.cs` |
| `AskResponse` | `src/AicontentdropCom/Models/AskResponse.cs` |
| `AskNaturalLanguageError` | `src/AicontentdropCom/Errors/AskNaturalLanguageError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### AskNaturalLanguageGet

- **Signature**: `AskNaturalLanguageGet(AskNaturalLanguageGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`
- **Returns**: `AskResponse`
- **Error**: `ApiException<AskNaturalLanguageGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AskNaturalLanguageGetRequest` | `src/AicontentdropCom/Requests/Discovery/AskNaturalLanguageGetRequest.cs` |
| `AskResponse` | `src/AicontentdropCom/Models/AskResponse.cs` |
| `AskNaturalLanguageGetError` | `src/AicontentdropCom/Errors/AskNaturalLanguageGetError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### GetAgentSkillsIndex

- **Signature**: `GetAgentSkillsIndex(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AgentSkillsIndex`
- **Error**: `ApiException<GetAgentSkillsIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AgentSkillsIndex` | `src/AicontentdropCom/Models/AgentSkillsIndex.cs` |
| `GetAgentSkillsIndexError` | `src/AicontentdropCom/Errors/GetAgentSkillsIndexError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### GetApiIndex

- **Signature**: `GetApiIndex(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1Response`
- **Error**: `ApiException<GetApiIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `V1Response` | `src/AicontentdropCom/Models/V1Response.cs` |
| `GetApiIndexError` | `src/AicontentdropCom/Errors/GetApiIndexError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

