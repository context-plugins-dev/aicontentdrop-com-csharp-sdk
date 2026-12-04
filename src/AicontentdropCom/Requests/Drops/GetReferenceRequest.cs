using System;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the GetReference operation.
/// </summary>
public sealed record GetReferenceRequest
{
    /// <summary>
    /// The <c>reference_id</c> from POST /v1/engine/analyze.
    /// </summary>
    public required Guid Id { get; init; }
}
