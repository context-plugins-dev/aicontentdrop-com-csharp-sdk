using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindImage>))]
public sealed class KindImage : OpenStringEnum<KindImage>
{
    private KindImage(string value) : base(value)
    {
    }

    public static readonly KindImage Image = new("image");

    public static readonly KindImage Video = new("video");

    public TResult Match<TResult>(Func<TResult> onImage, Func<TResult> onVideo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Image => onImage(),
            _ when this == Video => onVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onImage, Action onVideo, Action<string> otherwise)
    {
        if (this == Image) onImage();
        else if (this == Video) onVideo();
        else otherwise(Value);
    }
}
