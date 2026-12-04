using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the StartDrop operation.
/// </summary>
public sealed record StartDropRequest
{
    public required V1EngineRunsRequest Body { get; init; }
}
