using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>accept</c>: the piece stands. <c>retry</c>: a retry with one change to the prompt was proposed. <c>switch</c>: a retry on another model was proposed. <c>accepted_with_notes</c>: a retry was wanted but not proposed, so the piece stands and <c>offer</c> says what else to try. <c>unscored</c>: the piece was not reviewed this time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Verdict>))]
public sealed class Verdict : OpenStringEnum<Verdict>
{
    private Verdict(string value) : base(value)
    {
    }

    public static readonly Verdict Accept = new("accept");

    public static readonly Verdict Retry = new("retry");

    public static readonly Verdict Switch = new("switch");

    public static readonly Verdict AcceptedWithNotes = new("accepted_with_notes");

    public static readonly Verdict Unscored = new("unscored");

    public TResult Match<TResult>(Func<TResult> onAccept,
        Func<TResult> onRetry,
        Func<TResult> onSwitch,
        Func<TResult> onAcceptedWithNotes,
        Func<TResult> onUnscored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accept => onAccept(),
            _ when this == Retry => onRetry(),
            _ when this == Switch => onSwitch(),
            _ when this == AcceptedWithNotes => onAcceptedWithNotes(),
            _ when this == Unscored => onUnscored(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccept,
        Action onRetry,
        Action onSwitch,
        Action onAcceptedWithNotes,
        Action onUnscored,
        Action<string> otherwise)
    {
        if (this == Accept) onAccept();
        else if (this == Retry) onRetry();
        else if (this == Switch) onSwitch();
        else if (this == AcceptedWithNotes) onAcceptedWithNotes();
        else if (this == Unscored) onUnscored();
        else otherwise(Value);
    }
}
