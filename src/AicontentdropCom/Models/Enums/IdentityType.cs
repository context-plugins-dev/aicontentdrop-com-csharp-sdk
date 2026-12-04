using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IdentityType>))]
public sealed class IdentityType : OpenStringEnum<IdentityType>
{
    private IdentityType(string value) : base(value)
    {
    }

    public static readonly IdentityType Anonymous = new("anonymous");

    public TResult Match<TResult>(Func<TResult> onAnonymous, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Anonymous => onAnonymous(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnonymous, Action<string> otherwise)
    {
        if (this == Anonymous) onAnonymous();
        else otherwise(Value);
    }
}
