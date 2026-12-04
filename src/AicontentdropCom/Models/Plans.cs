using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record Plans
{
    [JsonPropertyName("object")]
    public string Object { get; } = "list";

    [JsonPropertyName("currency")]
    public string Currency { get; } = "usd";

    /// <summary>
    /// Post-deduct: credits are charged only when a generation succeeds, so there is no refund path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billing_model")]
    public string? BillingModel { get; init; }

    [JsonPropertyName("free_tier")]
    public required FreeTier FreeTier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("plans")]
    public required IReadOnlyList<PlansWithId> PlansValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One-time top-ups. Credits from a pack do not expire with the billing period.
    /// </summary>
    [JsonPropertyName("credit_packs")]
    public required IReadOnlyList<CreditPack> CreditPacks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("per_model_costs")]
    [Format(FormatKind.Uri)]
    public string? PerModelCosts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentation")]
    [Format(FormatKind.Uri)]
    public string? Documentation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Plans? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Currency.ValueEquals(other.Currency)
            && BillingModel.ValueEquals(other.BillingModel)
            && FreeTier.ValueEquals(other.FreeTier)
            && PlansValue.ValueEquals(other.PlansValue)
            && CreditPacks.ValueEquals(other.CreditPacks)
            && PerModelCosts.ValueEquals(other.PerModelCosts)
            && Documentation.ValueEquals(other.Documentation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Currency);
        hash.AddValue(BillingModel);
        hash.AddValue(FreeTier);
        hash.AddValue(PlansValue);
        hash.AddValue(CreditPacks);
        hash.AddValue(PerModelCosts);
        hash.AddValue(Documentation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
