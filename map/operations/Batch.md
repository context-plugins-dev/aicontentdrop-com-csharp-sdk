<!-- Generated file — do not edit; regenerated with the SDK. -->

# Batch — operations

Accessor: `client.Batch` · Source: `src/AicontentdropCom/Api/Batch.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RunBatch

- **Signature**: `RunBatch(RunBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `V1BatchResponse`
- **Error**: `ApiException<RunBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunBatchRequest` | `src/AicontentdropCom/Requests/Batch/RunBatchRequest.cs` |
| `V1BatchRequest` | `src/AicontentdropCom/Models/V1BatchRequest.cs` |
| `V1BatchResponse` | `src/AicontentdropCom/Models/V1BatchResponse.cs` |
| `RunBatchError` | `src/AicontentdropCom/Errors/RunBatchError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

