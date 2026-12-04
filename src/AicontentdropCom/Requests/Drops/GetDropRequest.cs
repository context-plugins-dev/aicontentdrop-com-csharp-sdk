using System;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the GetDrop operation.
/// </summary>
public sealed record GetDropRequest
{
    /// <summary>
    /// The drop's id, from POST /v1/engine/runs or GET /v1/engine/runs.
    /// </summary>
    public required Guid Id { get; init; }
}
