using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Which bucket of this drop's artifacts the ids live in.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Bucket>))]
public sealed class Bucket : OpenStringEnum<Bucket>
{
    private Bucket(string value) : base(value)
    {
    }

    public static readonly Bucket Brief = new("brief");

    public static readonly Bucket Videos = new("videos");

    public static readonly Bucket Images = new("images");

    public static readonly Bucket Ads = new("ads");

    public static readonly Bucket Research = new("research");

    public static readonly Bucket Concepts = new("concepts");

    public static readonly Bucket Storyboards = new("storyboards");

    public static readonly Bucket Boards = new("boards");

    public static readonly Bucket Quotes = new("quotes");

    public TResult Match<TResult>(Func<TResult> onBrief,
        Func<TResult> onVideos,
        Func<TResult> onImages,
        Func<TResult> onAds,
        Func<TResult> onResearch,
        Func<TResult> onConcepts,
        Func<TResult> onStoryboards,
        Func<TResult> onBoards,
        Func<TResult> onQuotes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Brief => onBrief(),
            _ when this == Videos => onVideos(),
            _ when this == Images => onImages(),
            _ when this == Ads => onAds(),
            _ when this == Research => onResearch(),
            _ when this == Concepts => onConcepts(),
            _ when this == Storyboards => onStoryboards(),
            _ when this == Boards => onBoards(),
            _ when this == Quotes => onQuotes(),
            _ => otherwise(Value)
        };

    public void Match(Action onBrief,
        Action onVideos,
        Action onImages,
        Action onAds,
        Action onResearch,
        Action onConcepts,
        Action onStoryboards,
        Action onBoards,
        Action onQuotes,
        Action<string> otherwise)
    {
        if (this == Brief) onBrief();
        else if (this == Videos) onVideos();
        else if (this == Images) onImages();
        else if (this == Ads) onAds();
        else if (this == Research) onResearch();
        else if (this == Concepts) onConcepts();
        else if (this == Storyboards) onStoryboards();
        else if (this == Boards) onBoards();
        else if (this == Quotes) onQuotes();
        else otherwise(Value);
    }
}
