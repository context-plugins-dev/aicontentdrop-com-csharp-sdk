using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record PlansWithId
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("price_usd_per_month")]
    public required double PriceUsdPerMonth { get; init; }

    /// <summary>
    /// Monthly rate when billed annually, not a yearly total. Null when the plan has no annual option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price_usd_per_month_billed_annually")]
    public double? PriceUsdPerMonthBilledAnnually { get; init; }

    [JsonPropertyName("credits_per_month")]
    public required int CreditsPerMonth { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_quality")]
    public string? MaxQuality { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("popular")]
    public bool? Popular { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("features")]
    public IReadOnlyList<string>? Features { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkout_url")]
    [Format(FormatKind.Uri)]
    public string? CheckoutUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlansWithId? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && PriceUsdPerMonth.ValueEquals(other.PriceUsdPerMonth)
            && PriceUsdPerMonthBilledAnnually.ValueEquals(other.PriceUsdPerMonthBilledAnnually)
            && CreditsPerMonth.ValueEquals(other.CreditsPerMonth)
            && MaxQuality.ValueEquals(other.MaxQuality)
            && Popular.ValueEquals(other.Popular)
            && Features.ValueEquals(other.Features)
            && CheckoutUrl.ValueEquals(other.CheckoutUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(PriceUsdPerMonth);
        hash.AddValue(PriceUsdPerMonthBilledAnnually);
        hash.AddValue(CreditsPerMonth);
        hash.AddValue(MaxQuality);
        hash.AddValue(Popular);
        hash.AddValue(Features);
        hash.AddValue(CheckoutUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
