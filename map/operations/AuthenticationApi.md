<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuthenticationApi — operations

Accessor: `client.AuthenticationApi` · Source: `src/AicontentdropCom/Api/AuthenticationApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### InitiateSignup

- **Signature**: `InitiateSignup(InitiateSignupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SignupInitiated`
- **Error**: `ApiException<InitiateSignupError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500, 502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiateSignupRequest` | `src/AicontentdropCom/Requests/AuthenticationApi/InitiateSignupRequest.cs` |
| `V1AuthRegisterRequest` | `src/AicontentdropCom/Models/V1AuthRegisterRequest.cs` |
| `SignupInitiated` | `src/AicontentdropCom/Models/SignupInitiated.cs` |
| `InitiateSignupError` | `src/AicontentdropCom/Errors/InitiateSignupError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

