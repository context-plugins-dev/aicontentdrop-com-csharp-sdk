using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Actor>))]
public sealed class Actor : OpenStringEnum<Actor>
{
    private Actor(string value) : base(value)
    {
    }

    public static readonly Actor Human = new("human");

    public TResult Match<TResult>(Func<TResult> onHuman, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Human => onHuman(),
            _ => otherwise(Value)
        };

    public void Match(Action onHuman, Action<string> otherwise)
    {
        if (this == Human) onHuman();
        else otherwise(Value);
    }
}
