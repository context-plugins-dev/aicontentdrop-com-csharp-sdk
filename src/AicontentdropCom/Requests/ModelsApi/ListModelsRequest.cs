using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Requests.ModelsApi;

/// <summary>
/// The inputs of the ListModels operation.
/// </summary>
public sealed record ListModelsRequest
{
    /// <summary>
    /// Catalogue to list
    /// </summary>
    public TypeEnum Type { get; init; } = TypeEnum.Video;

    /// <summary>
    /// Only models costing at most this many credits per generation
    /// </summary>
    public double? MaxCredits { get; init; }
}
