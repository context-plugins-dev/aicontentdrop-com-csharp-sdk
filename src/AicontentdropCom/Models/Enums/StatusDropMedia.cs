using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusDropMedia>))]
public sealed class StatusDropMedia : OpenStringEnum<StatusDropMedia>
{
    private StatusDropMedia(string value) : base(value)
    {
    }

    public static readonly StatusDropMedia Ready = new("ready");

    public static readonly StatusDropMedia Pending = new("pending");

    public static readonly StatusDropMedia Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onPending, Action onFailed, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
