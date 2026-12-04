using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Recorded when the drop is created and never read from the wire again.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Proposal = new("proposal");

    public static readonly Mode Produce = new("produce");

    public TResult Match<TResult>(Func<TResult> onProposal, Func<TResult> onProduce, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Proposal => onProposal(),
            _ when this == Produce => onProduce(),
            _ => otherwise(Value)
        };

    public void Match(Action onProposal, Action onProduce, Action<string> otherwise)
    {
        if (this == Proposal) onProposal();
        else if (this == Produce) onProduce();
        else otherwise(Value);
    }
}
