using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Which kind of artifact it is. Optional; it settles which one is meant when two kinds share an id.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BucketV1EngineRunsActionsRequest>))]
public sealed class BucketV1EngineRunsActionsRequest : OpenStringEnum<BucketV1EngineRunsActionsRequest>
{
    private BucketV1EngineRunsActionsRequest(string value) : base(value)
    {
    }

    public static readonly BucketV1EngineRunsActionsRequest Research = new("research");

    public static readonly BucketV1EngineRunsActionsRequest Concepts = new("concepts");

    public static readonly BucketV1EngineRunsActionsRequest Storyboards = new("storyboards");

    public static readonly BucketV1EngineRunsActionsRequest Images = new("images");

    public static readonly BucketV1EngineRunsActionsRequest Videos = new("videos");

    public static readonly BucketV1EngineRunsActionsRequest Ads = new("ads");

    public TResult Match<TResult>(Func<TResult> onResearch,
        Func<TResult> onConcepts,
        Func<TResult> onStoryboards,
        Func<TResult> onImages,
        Func<TResult> onVideos,
        Func<TResult> onAds,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Research => onResearch(),
            _ when this == Concepts => onConcepts(),
            _ when this == Storyboards => onStoryboards(),
            _ when this == Images => onImages(),
            _ when this == Videos => onVideos(),
            _ when this == Ads => onAds(),
            _ => otherwise(Value)
        };

    public void Match(Action onResearch,
        Action onConcepts,
        Action onStoryboards,
        Action onImages,
        Action onVideos,
        Action onAds,
        Action<string> otherwise)
    {
        if (this == Research) onResearch();
        else if (this == Concepts) onConcepts();
        else if (this == Storyboards) onStoryboards();
        else if (this == Images) onImages();
        else if (this == Videos) onVideos();
        else if (this == Ads) onAds();
        else otherwise(Value);
    }
}
