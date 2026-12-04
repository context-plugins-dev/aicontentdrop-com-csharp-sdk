using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// Who holds the rights to a reference, confirmed by the caller. Required for a video; an image may carry it too.
/// </summary>
public record ReferenceRights
{
    /// <summary>
    /// <c>own_work</c>: the caller made it. <c>licensed</c>: the caller holds a licence for it. <c>permission</c>: the rights holder agreed to this use.
    /// </summary>
    [JsonPropertyName("basis")]
    public required Basis Basis
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Must be true: the caller confirms the basis.
    /// </summary>
    [JsonPropertyName("confirmed")]
    public bool Confirmed { get; } = true;
}
