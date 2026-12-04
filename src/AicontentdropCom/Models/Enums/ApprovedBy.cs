using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Present only when the drop's own credit limit approved this price, not a person.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovedBy>))]
public sealed class ApprovedBy : OpenStringEnum<ApprovedBy>
{
    private ApprovedBy(string value) : base(value)
    {
    }

    public static readonly ApprovedBy RunLimit = new("run_limit");

    public TResult Match<TResult>(Func<TResult> onRunLimit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RunLimit => onRunLimit(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunLimit, Action<string> otherwise)
    {
        if (this == RunLimit) onRunLimit();
        else otherwise(Value);
    }
}
