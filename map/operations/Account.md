<!-- Generated file — do not edit; regenerated with the SDK. -->

# Account — operations

Accessor: `client.Account` · Source: `src/AicontentdropCom/Api/Account.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClaimAgentToken

- **Signature**: `ClaimAgentToken(ClaimAgentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AgentTokenClaim`
- **Error**: `ApiException<ClaimAgentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClaimAgentTokenRequest` | `src/AicontentdropCom/Requests/Account/ClaimAgentTokenRequest.cs` |
| `AgentAuthClaimRequest` | `src/AicontentdropCom/Models/AgentAuthClaimRequest.cs` |
| `AgentTokenClaim` | `src/AicontentdropCom/Models/AgentTokenClaim.cs` |
| `ClaimAgentTokenError` | `src/AicontentdropCom/Errors/ClaimAgentTokenError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### GetAccount

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1MeResponse`
- **Error**: `ApiException<GetAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `V1MeResponse` | `src/AicontentdropCom/Models/V1MeResponse.cs` |
| `GetAccountError` | `src/AicontentdropCom/Errors/GetAccountError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### RegisterAgent

- **Signature**: `RegisterAgent(RegisterAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AgentRegistration`
- **Error**: `ApiException<RegisterAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterAgentRequest` | `src/AicontentdropCom/Requests/Account/RegisterAgentRequest.cs` |
| `AgentAuthRegisterRequest` | `src/AicontentdropCom/Models/AgentAuthRegisterRequest.cs` |
| `AgentRegistration` | `src/AicontentdropCom/Models/AgentRegistration.cs` |
| `RegisterAgentError` | `src/AicontentdropCom/Errors/RegisterAgentError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### RevokeAgentToken

- **Signature**: `RevokeAgentToken(RevokeAgentTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AgentAuthRevokeResponse`
- **Error**: `ApiException<RevokeAgentTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeAgentTokenRequest` | `src/AicontentdropCom/Requests/Account/RevokeAgentTokenRequest.cs` |
| `AgentAuthRevokeRequest` | `src/AicontentdropCom/Models/AgentAuthRevokeRequest.cs` |
| `AgentAuthRevokeResponse` | `src/AicontentdropCom/Models/AgentAuthRevokeResponse.cs` |
| `RevokeAgentTokenError` | `src/AicontentdropCom/Errors/RevokeAgentTokenError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

