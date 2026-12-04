using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>formats</c> counts the proven ad formats ranked against the brief; <c>analysed</c> never means watched, so read <c>coverage</c> beside it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Word>))]
public sealed class Word : OpenStringEnum<Word>
{
    private Word(string value) : base(value)
    {
    }

    public static readonly Word Retrieved = new("retrieved");

    public static readonly Word Analysed = new("analysed");

    public static readonly Word Formats = new("formats");

    public static readonly Word Selected = new("selected");

    public static readonly Word Generated = new("generated");

    public static readonly Word Checked = new("checked");

    public TResult Match<TResult>(Func<TResult> onRetrieved,
        Func<TResult> onAnalysed,
        Func<TResult> onFormats,
        Func<TResult> onSelected,
        Func<TResult> onGenerated,
        Func<TResult> onChecked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retrieved => onRetrieved(),
            _ when this == Analysed => onAnalysed(),
            _ when this == Formats => onFormats(),
            _ when this == Selected => onSelected(),
            _ when this == Generated => onGenerated(),
            _ when this == Checked => onChecked(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetrieved,
        Action onAnalysed,
        Action onFormats,
        Action onSelected,
        Action onGenerated,
        Action onChecked,
        Action<string> otherwise)
    {
        if (this == Retrieved) onRetrieved();
        else if (this == Analysed) onAnalysed();
        else if (this == Formats) onFormats();
        else if (this == Selected) onSelected();
        else if (this == Generated) onGenerated();
        else if (this == Checked) onChecked();
        else otherwise(Value);
    }
}
