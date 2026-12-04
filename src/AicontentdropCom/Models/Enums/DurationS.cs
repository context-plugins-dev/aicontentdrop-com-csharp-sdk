using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Running time in seconds. A still image has none.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<DurationS>))]
public sealed class DurationS : OpenIntEnum<DurationS>
{
    private DurationS(long value) : base(value)
    {
    }

    public static readonly DurationS Value5 = new(5L);

    public static readonly DurationS Value10 = new(10L);

    public static readonly DurationS Value15 = new(15L);

    public static readonly DurationS Value20 = new(20L);

    public static readonly DurationS Value30 = new(30L);

    public static readonly DurationS Value60 = new(60L);

    public TResult Match<TResult>(Func<TResult> onValue5,
        Func<TResult> onValue10,
        Func<TResult> onValue15,
        Func<TResult> onValue20,
        Func<TResult> onValue30,
        Func<TResult> onValue60,
        Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value5 => onValue5(),
            _ when this == Value10 => onValue10(),
            _ when this == Value15 => onValue15(),
            _ when this == Value20 => onValue20(),
            _ when this == Value30 => onValue30(),
            _ when this == Value60 => onValue60(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue5,
        Action onValue10,
        Action onValue15,
        Action onValue20,
        Action onValue30,
        Action onValue60,
        Action<long> otherwise)
    {
        if (this == Value5) onValue5();
        else if (this == Value10) onValue10();
        else if (this == Value15) onValue15();
        else if (this == Value20) onValue20();
        else if (this == Value30) onValue30();
        else if (this == Value60) onValue60();
        else otherwise(Value);
    }
}
