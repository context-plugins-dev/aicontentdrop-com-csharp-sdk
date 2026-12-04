using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Batch;

/// <summary>
/// The inputs of the RunBatch operation.
/// </summary>
public sealed record RunBatchRequest
{
    public required V1BatchRequest Body { get; init; }
}
