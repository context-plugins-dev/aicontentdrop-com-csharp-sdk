using System;
using System.ComponentModel.DataAnnotations;
using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the ActOnDropArtifact operation.
/// </summary>
public sealed record ActOnDropArtifactRequest
{
    /// <summary>
    /// The drop's id, from POST /v1/engine/runs or GET /v1/engine/runs.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The <c>id</c> of one entry in the artifact's <c>actions</c> list.
    /// </summary>
    [MinLength(1)]
    public required string ActionId { get; init; }

    public required V1EngineRunsActionsRequest Body { get; init; }
}
