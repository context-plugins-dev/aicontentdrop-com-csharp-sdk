using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Which surface opened the drop. Provenance only; nothing branches on it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceV1EngineChatRequest>))]
public sealed class SourceV1EngineChatRequest : OpenStringEnum<SourceV1EngineChatRequest>
{
    private SourceV1EngineChatRequest(string value) : base(value)
    {
    }

    public static readonly SourceV1EngineChatRequest Url = new("url");

    public static readonly SourceV1EngineChatRequest EmbedVideoStudio = new("embed:video-studio");

    public static readonly SourceV1EngineChatRequest EmbedImages = new("embed:images");

    public static readonly SourceV1EngineChatRequest EmbedMarketplace = new("embed:marketplace");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onEmbedVideoStudio,
        Func<TResult> onEmbedImages,
        Func<TResult> onEmbedMarketplace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == EmbedVideoStudio => onEmbedVideoStudio(),
            _ when this == EmbedImages => onEmbedImages(),
            _ when this == EmbedMarketplace => onEmbedMarketplace(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl,
        Action onEmbedVideoStudio,
        Action onEmbedImages,
        Action onEmbedMarketplace,
        Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == EmbedVideoStudio) onEmbedVideoStudio();
        else if (this == EmbedImages) onEmbedImages();
        else if (this == EmbedMarketplace) onEmbedMarketplace();
        else otherwise(Value);
    }
}
