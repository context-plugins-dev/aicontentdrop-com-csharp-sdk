using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.ModelsApi;

/// <summary>
/// The inputs of the EstimateCostBatch operation.
/// </summary>
public sealed record EstimateCostBatchRequest
{
    public required V1ModelsCostRequest Body { get; init; }
}
