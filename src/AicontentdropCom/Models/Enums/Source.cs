using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Where the fields came from.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Chips = new("chips");

    public static readonly Source Judge = new("judge");

    public static readonly Source Url = new("url");

    public static readonly Source Fallback = new("fallback");

    public TResult Match<TResult>(Func<TResult> onChips,
        Func<TResult> onJudge,
        Func<TResult> onUrl,
        Func<TResult> onFallback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Chips => onChips(),
            _ when this == Judge => onJudge(),
            _ when this == Url => onUrl(),
            _ when this == Fallback => onFallback(),
            _ => otherwise(Value)
        };

    public void Match(Action onChips, Action onJudge, Action onUrl, Action onFallback, Action<string> otherwise)
    {
        if (this == Chips) onChips();
        else if (this == Judge) onJudge();
        else if (this == Url) onUrl();
        else if (this == Fallback) onFallback();
        else otherwise(Value);
    }
}
