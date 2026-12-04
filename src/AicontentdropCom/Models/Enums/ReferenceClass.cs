using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// What kind of material a reference is, as the reading judged it or as the caller set it: <c>cel_anime</c> (cel anime), <c>western_animation</c> (Western animation), <c>3d_animation</c> (3D animation), <c>live_action</c> (live action), <c>ugc</c> (a creator video), <c>product</c> (a product shot), <c>unknown</c> (not sure yet). It steers how a drop directs and reviews the work.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReferenceClass>))]
public sealed class ReferenceClass : OpenStringEnum<ReferenceClass>
{
    private ReferenceClass(string value) : base(value)
    {
    }

    public static readonly ReferenceClass CelAnime = new("cel_anime");

    public static readonly ReferenceClass WesternAnimation = new("western_animation");

    public static readonly ReferenceClass _3DAnimation = new("3d_animation");

    public static readonly ReferenceClass LiveAction = new("live_action");

    public static readonly ReferenceClass Ugc = new("ugc");

    public static readonly ReferenceClass Product = new("product");

    public static readonly ReferenceClass Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onCelAnime,
        Func<TResult> onWesternAnimation,
        Func<TResult> on_3DAnimation,
        Func<TResult> onLiveAction,
        Func<TResult> onUgc,
        Func<TResult> onProduct,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CelAnime => onCelAnime(),
            _ when this == WesternAnimation => onWesternAnimation(),
            _ when this == _3DAnimation => on_3DAnimation(),
            _ when this == LiveAction => onLiveAction(),
            _ when this == Ugc => onUgc(),
            _ when this == Product => onProduct(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onCelAnime,
        Action onWesternAnimation,
        Action on_3DAnimation,
        Action onLiveAction,
        Action onUgc,
        Action onProduct,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == CelAnime) onCelAnime();
        else if (this == WesternAnimation) onWesternAnimation();
        else if (this == _3DAnimation) on_3DAnimation();
        else if (this == LiveAction) onLiveAction();
        else if (this == Ugc) onUgc();
        else if (this == Product) onProduct();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
