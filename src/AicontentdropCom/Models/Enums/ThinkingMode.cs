using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// How much effort to spend planning the turn. Depth only — it changes no capability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThinkingMode>))]
public sealed class ThinkingMode : OpenStringEnum<ThinkingMode>
{
    private ThinkingMode(string value) : base(value)
    {
    }

    public static readonly ThinkingMode Normal = new("normal");

    public static readonly ThinkingMode Deep = new("deep");

    public TResult Match<TResult>(Func<TResult> onNormal, Func<TResult> onDeep, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Normal => onNormal(),
            _ when this == Deep => onDeep(),
            _ => otherwise(Value)
        };

    public void Match(Action onNormal, Action onDeep, Action<string> otherwise)
    {
        if (this == Normal) onNormal();
        else if (this == Deep) onDeep();
        else otherwise(Value);
    }
}
