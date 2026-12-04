using AicontentdropCom.Models;

namespace AicontentdropCom.Requests.AuthenticationApi;

/// <summary>
/// The inputs of the InitiateSignup operation.
/// </summary>
public sealed record InitiateSignupRequest
{
    public required V1AuthRegisterRequest Body { get; init; }
}
