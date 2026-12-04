using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

/// <summary>
/// 202 from POST /v1/auth/register. The account is NOT usable yet — a human must click the emailed link. Relay <c>message_for_human</c> to your user rather than reporting success.
/// </summary>
public record SignupInitiated
{
    [JsonPropertyName("status")]
    public string Status { get; } = "human_action_required";

    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Written to be repeated verbatim to the person you are acting for.
    /// </summary>
    [JsonPropertyName("message_for_human")]
    public required string MessageForHuman
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("next_step")]
    public required NextStep NextStep
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("free_credits")]
    public required FreeCredits FreeCredits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Surfaces usable immediately, so a blocked journey continues instead of stopping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("available_without_an_account")]
    public IReadOnlyDictionary<string, string>? AvailableWithoutAnAccount
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("after_verification")]
    public IReadOnlyDictionary<string, string>? AfterVerification
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentation")]
    [Format(FormatKind.Uri)]
    public string? Documentation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SignupInitiated? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Email.ValueEquals(other.Email)
            && MessageForHuman.ValueEquals(other.MessageForHuman)
            && NextStep.ValueEquals(other.NextStep)
            && FreeCredits.ValueEquals(other.FreeCredits)
            && AvailableWithoutAnAccount.ValueEquals(other.AvailableWithoutAnAccount)
            && AfterVerification.ValueEquals(other.AfterVerification)
            && Documentation.ValueEquals(other.Documentation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Email);
        hash.AddValue(MessageForHuman);
        hash.AddValue(NextStep);
        hash.AddValue(FreeCredits);
        hash.AddValue(AvailableWithoutAnAccount);
        hash.AddValue(AfterVerification);
        hash.AddValue(Documentation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
