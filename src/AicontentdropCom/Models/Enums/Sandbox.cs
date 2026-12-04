using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sandbox>))]
public sealed class Sandbox : OpenStringEnum<Sandbox>
{
    private Sandbox(string value) : base(value)
    {
    }

    public static readonly Sandbox True = new("true");

    public TResult Match<TResult>(Func<TResult> onTrue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else otherwise(Value);
    }
}
