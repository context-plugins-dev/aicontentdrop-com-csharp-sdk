<!-- Generated file — do not edit; regenerated with the SDK. -->

# Generation — operations

Accessor: `client.Generation` · Source: `src/AicontentdropCom/Api/Generation.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GenerateImage

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GenerateImage(GenerateImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `sandbox` ← `Sandbox`
- **Returns**: `GenerationAccepted`
- **Error**: `ApiException<GenerateImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenerationError([NotNullWhen(true)] out GenerationError? value)` [400, 402, 409] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateImageRequest` | `src/AicontentdropCom/Requests/Generation/GenerateImageRequest.cs` |
| `Sandbox` | `src/AicontentdropCom/Models/Enums/Sandbox.cs` |
| `XSandbox` | `src/AicontentdropCom/Models/Enums/XSandbox.cs` |
| `V1GenerateImageRequest` | `src/AicontentdropCom/Models/V1GenerateImageRequest.cs` |
| `GenerationAccepted` | `src/AicontentdropCom/Models/GenerationAccepted.cs` |
| `GenerateImageError` | `src/AicontentdropCom/Errors/GenerateImageError.cs` |
| `GenerationError` | `src/AicontentdropCom/Models/GenerationError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### GenerateVideo

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GenerateVideo(GenerateVideoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `sandbox` ← `Sandbox`
- **Returns**: `GenerationAccepted`
- **Error**: `ApiException<GenerateVideoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenerationError([NotNullWhen(true)] out GenerationError? value)` [400, 402, 409] · `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateVideoRequest` | `src/AicontentdropCom/Requests/Generation/GenerateVideoRequest.cs` |
| `Sandbox` | `src/AicontentdropCom/Models/Enums/Sandbox.cs` |
| `XSandbox` | `src/AicontentdropCom/Models/Enums/XSandbox.cs` |
| `V1GenerateVideoRequest` | `src/AicontentdropCom/Models/V1GenerateVideoRequest.cs` |
| `GenerationAccepted` | `src/AicontentdropCom/Models/GenerationAccepted.cs` |
| `GenerateVideoError` | `src/AicontentdropCom/Errors/GenerateVideoError.cs` |
| `GenerationError` | `src/AicontentdropCom/Models/GenerationError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### GetVideo

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetVideo(GetVideoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Video`
- **Error**: `ApiException<GetVideoError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVideoRequest` | `src/AicontentdropCom/Requests/Generation/GetVideoRequest.cs` |
| `Video` | `src/AicontentdropCom/Models/Video.cs` |
| `GetVideoError` | `src/AicontentdropCom/Errors/GetVideoError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### ListVideos

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ListVideos(ListVideosRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `offset` ← `Offset`
- **Returns**: `V1VideosResponse`
- **Error**: `ApiException<ListVideosError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVideosRequest` | `src/AicontentdropCom/Requests/Generation/ListVideosRequest.cs` |
| `V1VideosResponse` | `src/AicontentdropCom/Models/V1VideosResponse.cs` |
| `ListVideosError` | `src/AicontentdropCom/Errors/ListVideosError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

