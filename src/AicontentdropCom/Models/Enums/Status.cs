using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Idle = new("idle");

    public static readonly Status Running = new("running");

    public static readonly Status WaitingInput = new("waiting_input");

    public static readonly Status WaitingApproval = new("waiting_approval");

    public static readonly Status Failed = new("failed");

    public static readonly Status Done = new("done");

    public static readonly Status Cancelled = new("cancelled");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onRunning,
        Func<TResult> onWaitingInput,
        Func<TResult> onWaitingApproval,
        Func<TResult> onFailed,
        Func<TResult> onDone,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == Running => onRunning(),
            _ when this == WaitingInput => onWaitingInput(),
            _ when this == WaitingApproval => onWaitingApproval(),
            _ when this == Failed => onFailed(),
            _ when this == Done => onDone(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle,
        Action onRunning,
        Action onWaitingInput,
        Action onWaitingApproval,
        Action onFailed,
        Action onDone,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == Running) onRunning();
        else if (this == WaitingInput) onWaitingInput();
        else if (this == WaitingApproval) onWaitingApproval();
        else if (this == Failed) onFailed();
        else if (this == Done) onDone();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
