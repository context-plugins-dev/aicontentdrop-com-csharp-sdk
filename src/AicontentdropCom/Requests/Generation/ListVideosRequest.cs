using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Requests.Generation;

/// <summary>
/// The inputs of the ListVideos operation.
/// </summary>
public sealed record ListVideosRequest
{
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Opaque cursor from a previous response<c>s </c>next_cursor`. Preferred over offset: stable while the list grows.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Legacy offset paging. Kept for existing clients; prefer <c>cursor</c>, which does not skip or duplicate rows when new generations arrive mid-scan.
    /// </summary>
    [Minimum(0)]
    public int Offset { get; init; } = 0;
}
