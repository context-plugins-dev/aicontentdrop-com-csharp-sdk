using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Decision>))]
public sealed class Decision : OpenStringEnum<Decision>
{
    private Decision(string value) : base(value)
    {
    }

    public static readonly Decision Approve = new("approve");

    public static readonly Decision Decline = new("decline");

    public TResult Match<TResult>(Func<TResult> onApprove, Func<TResult> onDecline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approve => onApprove(),
            _ when this == Decline => onDecline(),
            _ => otherwise(Value)
        };

    public void Match(Action onApprove, Action onDecline, Action<string> otherwise)
    {
        if (this == Approve) onApprove();
        else if (this == Decline) onDecline();
        else otherwise(Value);
    }
}
