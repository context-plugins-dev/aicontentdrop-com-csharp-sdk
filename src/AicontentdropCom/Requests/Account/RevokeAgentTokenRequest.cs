using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Account;

/// <summary>
/// The inputs of the RevokeAgentToken operation.
/// </summary>
public sealed record RevokeAgentTokenRequest
{
    public required AgentAuthRevokeRequest Body { get; init; }
}
