using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// 201 from POST /agent/auth/register. One unauthenticated call returns a usable read-scope bearer token — no email, no human, no approval.
/// </summary>
public record AgentRegistration
{
    [JsonPropertyName("client_id")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Shown once. Needed only to claim the client against a real account later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_secret")]
    public string? ClientSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_name")]
    public string? ClientName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identity_type")]
    public IdentityType? IdentityType { get; init; }

    /// <summary>
    /// Send as <c>Authorization: Bearer &lt;token&gt;</c>.
    /// </summary>
    [JsonPropertyName("access_token")]
    public required string AccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("token_type")]
    public string TokenType { get; } = "Bearer";

    /// <summary>
    /// Seconds until expiry (86400).
    /// </summary>
    [JsonPropertyName("expires_in")]
    public required int ExpiresIn { get; init; }

    /// <summary>
    /// Unix seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expires_at")]
    public int? ExpiresAt { get; init; }

    /// <summary>
    /// Read only. This token cannot spend credits.
    /// </summary>
    [JsonPropertyName("scope")]
    public string Scope { get; } = "read";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claim_uri")]
    [Format(FormatKind.Uri)]
    public string? ClaimUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revocation_uri")]
    [Format(FormatKind.Uri)]
    public string? RevocationUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentation")]
    [Format(FormatKind.Uri)]
    public string? Documentation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
