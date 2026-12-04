using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Account;

/// <summary>
/// The inputs of the ClaimAgentToken operation.
/// </summary>
public sealed record ClaimAgentTokenRequest
{
    public required AgentAuthClaimRequest Body { get; init; }
}
