using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusDropToolGroup>))]
public sealed class StatusDropToolGroup : OpenStringEnum<StatusDropToolGroup>
{
    private StatusDropToolGroup(string value) : base(value)
    {
    }

    public static readonly StatusDropToolGroup Running = new("running");

    public static readonly StatusDropToolGroup Complete = new("complete");

    public static readonly StatusDropToolGroup Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onComplete, Action onFailed, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
