using System.ComponentModel.DataAnnotations;

namespace AicontentdropCom.Requests.Discovery;

/// <summary>
/// The inputs of the AskNaturalLanguageGet operation.
/// </summary>
public sealed record AskNaturalLanguageGetRequest
{
    /// <summary>
    /// The question, in natural language
    /// </summary>
    [MaxLength(500)]
    public required string Query { get; init; }
}
