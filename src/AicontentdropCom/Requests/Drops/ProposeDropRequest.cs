using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the ProposeDrop operation.
/// </summary>
public sealed record ProposeDropRequest
{
    public required V1EngineRunsProposeRequest Body { get; init; }
}
