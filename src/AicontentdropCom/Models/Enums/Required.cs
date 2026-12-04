using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Only on <c>PLAN_REQUIRED</c>: the lowest plan that may start drops.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Required>))]
public sealed class Required : OpenStringEnum<Required>
{
    private Required(string value) : base(value)
    {
    }

    public static readonly Required Professional = new("professional");

    public TResult Match<TResult>(Func<TResult> onProfessional, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Professional => onProfessional(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfessional, Action<string> otherwise)
    {
        if (this == Professional) onProfessional();
        else otherwise(Value);
    }
}
