using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>analyzing</c> while it is being read, <c>ready</c> once the words are in, <c>failed</c> when the reading did not finish (<c>error_message</c> says why). A reading in the background reaches <c>ready</c> or <c>failed</c> by itself.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReferenceRead>))]
public sealed class StatusReferenceRead : OpenStringEnum<StatusReferenceRead>
{
    private StatusReferenceRead(string value) : base(value)
    {
    }

    public static readonly StatusReferenceRead Analyzing = new("analyzing");

    public static readonly StatusReferenceRead Ready = new("ready");

    public static readonly StatusReferenceRead Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onAnalyzing,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Analyzing => onAnalyzing(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnalyzing, Action onReady, Action onFailed, Action<string> otherwise)
    {
        if (this == Analyzing) onAnalyzing();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
