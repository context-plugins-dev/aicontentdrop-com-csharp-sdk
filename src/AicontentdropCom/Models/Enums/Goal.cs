using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Goal>))]
public sealed class Goal : OpenStringEnum<Goal>
{
    private Goal(string value) : base(value)
    {
    }

    public static readonly Goal Viral = new("viral");

    public static readonly Goal Sales = new("sales");

    public static readonly Goal Social = new("social");

    public TResult Match<TResult>(Func<TResult> onViral,
        Func<TResult> onSales,
        Func<TResult> onSocial,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Viral => onViral(),
            _ when this == Sales => onSales(),
            _ when this == Social => onSocial(),
            _ => otherwise(Value)
        };

    public void Match(Action onViral, Action onSales, Action onSocial, Action<string> otherwise)
    {
        if (this == Viral) onViral();
        else if (this == Sales) onSales();
        else if (this == Social) onSocial();
        else otherwise(Value);
    }
}
