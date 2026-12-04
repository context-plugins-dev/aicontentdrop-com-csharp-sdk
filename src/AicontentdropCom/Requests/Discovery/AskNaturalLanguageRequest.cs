using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Discovery;

/// <summary>
/// The inputs of the AskNaturalLanguage operation.
/// </summary>
public sealed record AskNaturalLanguageRequest
{
    public required AskRequest Body { get; init; }
}
