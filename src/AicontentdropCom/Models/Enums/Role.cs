using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Role>))]
public sealed class Role : OpenStringEnum<Role>
{
    private Role(string value) : base(value)
    {
    }

    public static readonly Role User = new("user");

    public static readonly Role Assistant = new("assistant");

    public static readonly Role Event = new("event");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onAssistant,
        Func<TResult> onEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Assistant => onAssistant(),
            _ when this == Event => onEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onAssistant, Action onEvent, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Assistant) onAssistant();
        else if (this == Event) onEvent();
        else otherwise(Value);
    }
}
