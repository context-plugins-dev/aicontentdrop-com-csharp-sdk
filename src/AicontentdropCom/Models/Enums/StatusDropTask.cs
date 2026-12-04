using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusDropTask>))]
public sealed class StatusDropTask : OpenStringEnum<StatusDropTask>
{
    private StatusDropTask(string value) : base(value)
    {
    }

    public static readonly StatusDropTask Queued = new("queued");

    public static readonly StatusDropTask Leased = new("leased");

    public static readonly StatusDropTask Running = new("running");

    public static readonly StatusDropTask WaitingApproval = new("waiting_approval");

    public static readonly StatusDropTask Succeeded = new("succeeded");

    public static readonly StatusDropTask Failed = new("failed");

    public static readonly StatusDropTask Cancelled = new("cancelled");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onLeased,
        Func<TResult> onRunning,
        Func<TResult> onWaitingApproval,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Leased => onLeased(),
            _ when this == Running => onRunning(),
            _ when this == WaitingApproval => onWaitingApproval(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onLeased,
        Action onRunning,
        Action onWaitingApproval,
        Action onSucceeded,
        Action onFailed,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Leased) onLeased();
        else if (this == Running) onRunning();
        else if (this == WaitingApproval) onWaitingApproval();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
