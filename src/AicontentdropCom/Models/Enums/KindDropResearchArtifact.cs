using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Absent means an ad the search returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KindDropResearchArtifact>))]
public sealed class KindDropResearchArtifact : OpenStringEnum<KindDropResearchArtifact>
{
    private KindDropResearchArtifact(string value) : base(value)
    {
    }

    public static readonly KindDropResearchArtifact Ad = new("ad");

    public static readonly KindDropResearchArtifact Format = new("format");

    public TResult Match<TResult>(Func<TResult> onAd, Func<TResult> onFormat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ad => onAd(),
            _ when this == Format => onFormat(),
            _ => otherwise(Value)
        };

    public void Match(Action onAd, Action onFormat, Action<string> otherwise)
    {
        if (this == Ad) onAd();
        else if (this == Format) onFormat();
        else otherwise(Value);
    }
}
