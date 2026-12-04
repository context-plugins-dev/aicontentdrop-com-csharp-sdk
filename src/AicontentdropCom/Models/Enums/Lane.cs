using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Which recipe to follow. GET /v1/engine/lanes says which ones are open for this account; a closed one is refused with its reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Lane>))]
public sealed class Lane : OpenStringEnum<Lane>
{
    private Lane(string value) : base(value)
    {
    }

    public static readonly Lane Cinematic = new("cinematic");

    public static readonly Lane Ugc = new("ugc");

    public static readonly Lane Marketing = new("marketing");

    public static readonly Lane Drama = new("drama");

    public static readonly Lane Recreate = new("recreate");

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
