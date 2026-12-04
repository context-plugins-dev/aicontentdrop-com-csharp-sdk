using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind>))]
public sealed class Kind : OpenStringEnum<Kind>
{
    private Kind(string value) : base(value)
    {
    }

    public static readonly Kind None = new("none");

    public static readonly Kind Upload = new("upload");

    public static readonly Kind Template = new("template");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onUpload,
        Func<TResult> onTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Upload => onUpload(),
            _ when this == Template => onTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onUpload, Action onTemplate, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Upload) onUpload();
        else if (this == Template) onTemplate();
        else otherwise(Value);
    }
}
