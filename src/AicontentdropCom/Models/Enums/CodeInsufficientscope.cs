using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Only on <c>insufficient_scope</c>: the engine's own code for the same refusal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeInsufficientscope>))]
public sealed class CodeInsufficientscope : OpenStringEnum<CodeInsufficientscope>
{
    private CodeInsufficientscope(string value) : base(value)
    {
    }

    public static readonly CodeInsufficientscope InsufficientScope = new("INSUFFICIENT_SCOPE");

    public TResult Match<TResult>(Func<TResult> onInsufficientScope, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InsufficientScope => onInsufficientScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsufficientScope, Action<string> otherwise)
    {
        if (this == InsufficientScope) onInsufficientScope();
        else otherwise(Value);
    }
}
