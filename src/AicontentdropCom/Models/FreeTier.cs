using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record FreeTier
{
    [JsonPropertyName("available")]
    public required bool Available { get; init; }

    [JsonPropertyName("credits")]
    public required int Credits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_usd")]
    public double? PriceUsd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("card_required")]
    public bool? CardRequired { get; init; }

    /// <summary>
    /// Granted once, on email confirmation, and stamped so it cannot be replayed.
    /// </summary>
    [JsonPropertyName("allocation")]
    public string Allocation { get; } = "one_time";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("renews")]
    public bool? Renews { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_confirmation_required")]
    public bool? EmailConfirmationRequired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signup_url")]
    [Format(FormatKind.Uri)]
    public string? SignupUrl { get; init; }

    /// <summary>
    /// POST here with the human's address to have a magic link sent; an agent cannot complete signup alone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agent_signup")]
    [Format(FormatKind.Uri)]
    public string? AgentSignup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
