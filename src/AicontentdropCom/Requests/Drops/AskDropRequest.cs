using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the AskDrop operation.
/// </summary>
public sealed record AskDropRequest
{
    /// <summary>
    /// With <c>Accept: application/json</c>, how long to hold the request for the turn to settle, in milliseconds counted from when the request arrives. Clamped to 5000-110000; without it the route holds a turn for 110 seconds. When the wait ends first the answer is 202 and the turn keeps going; nothing is cancelled. Ignored on a stream.
    /// </summary>
    [Minimum(5000)]
    [Maximum(110000)]
    public int? XAcdWaitMs { get; init; }

    public required V1EngineChatRequest Body { get; init; }
}
