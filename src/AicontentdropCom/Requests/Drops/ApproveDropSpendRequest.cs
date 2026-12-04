using System;
using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the ApproveDropSpend operation.
/// </summary>
public sealed record ApproveDropSpendRequest
{
    /// <summary>
    /// The drop's id, from POST /v1/engine/runs or GET /v1/engine/runs.
    /// </summary>
    public required Guid Id { get; init; }

    public required V1EngineRunsApproveRequest Body { get; init; }
}
