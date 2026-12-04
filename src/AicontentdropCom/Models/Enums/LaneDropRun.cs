using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Which recipe this drop follows. Null while the lane is still a question.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaneDropRun>))]
public sealed class LaneDropRun : OpenStringEnum<LaneDropRun>
{
    private LaneDropRun(string value) : base(value)
    {
    }

    public static readonly LaneDropRun Cinematic = new("cinematic");

    public static readonly LaneDropRun Ugc = new("ugc");

    public static readonly LaneDropRun Marketing = new("marketing");

    public static readonly LaneDropRun Drama = new("drama");

    public static readonly LaneDropRun Recreate = new("recreate");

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
