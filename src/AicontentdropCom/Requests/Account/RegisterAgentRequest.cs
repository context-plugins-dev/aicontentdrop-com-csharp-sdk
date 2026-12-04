using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.Account;

/// <summary>
/// The inputs of the RegisterAgent operation.
/// </summary>
public sealed record RegisterAgentRequest
{
    public AgentAuthRegisterRequest? Body { get; init; }
}
