using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>queue</c> adds a step, <c>edit_brief</c> changes the brief and lays the board out again, <c>requeue</c> makes an existing piece again.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Behavior>))]
public sealed class Behavior : OpenStringEnum<Behavior>
{
    private Behavior(string value) : base(value)
    {
    }

    public static readonly Behavior Queue = new("queue");

    public static readonly Behavior EditBrief = new("edit_brief");

    public static readonly Behavior Requeue = new("requeue");

    public TResult Match<TResult>(Func<TResult> onQueue,
        Func<TResult> onEditBrief,
        Func<TResult> onRequeue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queue => onQueue(),
            _ when this == EditBrief => onEditBrief(),
            _ when this == Requeue => onRequeue(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueue, Action onEditBrief, Action onRequeue, Action<string> otherwise)
    {
        if (this == Queue) onQueue();
        else if (this == EditBrief) onEditBrief();
        else if (this == Requeue) onRequeue();
        else otherwise(Value);
    }
}
