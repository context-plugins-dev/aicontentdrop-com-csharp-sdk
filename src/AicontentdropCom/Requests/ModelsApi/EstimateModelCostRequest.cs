using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Requests.ModelsApi;

/// <summary>
/// The inputs of the EstimateModelCost operation.
/// </summary>
public sealed record EstimateModelCostRequest
{
    /// <summary>
    /// Model ID, e.g. kling_3_0
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Number of generations to quote
    /// </summary>
    [Minimum(1)]
    public int Quantity { get; init; } = 1;
}
