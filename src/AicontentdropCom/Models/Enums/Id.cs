using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Id>))]
public sealed class Id : OpenStringEnum<Id>
{
    private Id(string value) : base(value)
    {
    }

    public static readonly Id Cinematic = new("cinematic");

    public static readonly Id Ugc = new("ugc");

    public static readonly Id Marketing = new("marketing");

    public static readonly Id Drama = new("drama");

    public static readonly Id Recreate = new("recreate");

    public TResult Match<TResult>(Func<TResult> onCinematic,
        Func<TResult> onUgc,
        Func<TResult> onMarketing,
        Func<TResult> onDrama,
        Func<TResult> onRecreate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cinematic => onCinematic(),
            _ when this == Ugc => onUgc(),
            _ when this == Marketing => onMarketing(),
            _ when this == Drama => onDrama(),
            _ when this == Recreate => onRecreate(),
            _ => otherwise(Value)
        };

    public void Match(Action onCinematic,
        Action onUgc,
        Action onMarketing,
        Action onDrama,
        Action onRecreate,
        Action<string> otherwise)
    {
        if (this == Cinematic) onCinematic();
        else if (this == Ugc) onUgc();
        else if (this == Marketing) onMarketing();
        else if (this == Drama) onDrama();
        else if (this == Recreate) onRecreate();
        else otherwise(Value);
    }
}
