using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BeatTag>))]
public sealed class BeatTag : OpenStringEnum<BeatTag>
{
    private BeatTag(string value) : base(value)
    {
    }

    public static readonly BeatTag Action = new("action");

    public static readonly BeatTag Camera = new("camera");

    public static readonly BeatTag Vfx = new("vfx");

    public static readonly BeatTag Dialogue = new("dialogue");

    public static readonly BeatTag Product = new("product");

    public static readonly BeatTag Emotion = new("emotion");

    public static readonly BeatTag Transition = new("transition");

    public static readonly BeatTag Performance = new("performance");

    public TResult Match<TResult>(Func<TResult> onAction,
        Func<TResult> onCamera,
        Func<TResult> onVfx,
        Func<TResult> onDialogue,
        Func<TResult> onProduct,
        Func<TResult> onEmotion,
        Func<TResult> onTransition,
        Func<TResult> onPerformance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Action => onAction(),
            _ when this == Camera => onCamera(),
            _ when this == Vfx => onVfx(),
            _ when this == Dialogue => onDialogue(),
            _ when this == Product => onProduct(),
            _ when this == Emotion => onEmotion(),
            _ when this == Transition => onTransition(),
            _ when this == Performance => onPerformance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAction,
        Action onCamera,
        Action onVfx,
        Action onDialogue,
        Action onProduct,
        Action onEmotion,
        Action onTransition,
        Action onPerformance,
        Action<string> otherwise)
    {
        if (this == Action) onAction();
        else if (this == Camera) onCamera();
        else if (this == Vfx) onVfx();
        else if (this == Dialogue) onDialogue();
        else if (this == Product) onProduct();
        else if (this == Emotion) onEmotion();
        else if (this == Transition) onTransition();
        else if (this == Performance) onPerformance();
        else otherwise(Value);
    }
}
