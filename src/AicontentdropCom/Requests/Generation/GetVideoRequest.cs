namespace AicontentdropCom.Requests.Generation;

/// <summary>
/// The inputs of the GetVideo operation.
/// </summary>
public sealed record GetVideoRequest
{
    public required string Id { get; init; }
}
