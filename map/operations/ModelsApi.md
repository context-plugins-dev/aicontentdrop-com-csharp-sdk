<!-- Generated file — do not edit; regenerated with the SDK. -->

# ModelsApi — operations

Accessor: `client.ModelsApi` · Source: `src/AicontentdropCom/Api/ModelsApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EstimateCostBatch

- **Signature**: `EstimateCostBatch(EstimateCostBatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `V1ModelsCostResponseEstimateCostBatch`
- **Error**: `ApiException<EstimateCostBatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EstimateCostBatchRequest` | `src/AicontentdropCom/Requests/ModelsApi/EstimateCostBatchRequest.cs` |
| `V1ModelsCostRequest` | `src/AicontentdropCom/Models/V1ModelsCostRequest.cs` |
| `V1ModelsCostResponseEstimateCostBatch` | `src/AicontentdropCom/Models/V1ModelsCostResponseEstimateCostBatch.cs` |
| `EstimateCostBatchError` | `src/AicontentdropCom/Errors/EstimateCostBatchError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### EstimateModelCost

- **Signature**: `EstimateModelCost(EstimateModelCostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `quantity` ← `Quantity`
- **Returns**: `V1ModelsCostResponse`
- **Error**: `ApiException<EstimateModelCostError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EstimateModelCostRequest` | `src/AicontentdropCom/Requests/ModelsApi/EstimateModelCostRequest.cs` |
| `V1ModelsCostResponse` | `src/AicontentdropCom/Models/V1ModelsCostResponse.cs` |
| `EstimateModelCostError` | `src/AicontentdropCom/Errors/EstimateModelCostError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### ListModels

- **Signature**: `ListModels(ListModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `type` ← `Type`, `max_credits` ← `MaxCredits`
- **Returns**: `V1ModelsResponse`
- **Error**: `ApiException<ListModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListModelsRequest` | `src/AicontentdropCom/Requests/ModelsApi/ListModelsRequest.cs` |
| `TypeEnum` | `src/AicontentdropCom/Models/Enums/TypeEnum.cs` |
| `V1ModelsResponse` | `src/AicontentdropCom/Models/V1ModelsResponse.cs` |
| `ListModelsError` | `src/AicontentdropCom/Errors/ListModelsError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

### ListPlans

- **Signature**: `ListPlans(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Plans`
- **Error**: `ApiException<ListPlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Plans` | `src/AicontentdropCom/Models/Plans.cs` |
| `ListPlansError` | `src/AicontentdropCom/Errors/ListPlansError.cs` |
| `Error` | `src/AicontentdropCom/Models/Error.cs` |

