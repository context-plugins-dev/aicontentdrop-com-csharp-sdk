using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// A refusal approving cannot lift: <c>over_budget</c> (the step would pass the drop's credit limit; raise it with PATCH budget_credits) or <c>no_limit</c> (the drop goes ahead on its own with no limit set).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Refusal>))]
public sealed class Refusal : OpenStringEnum<Refusal>
{
    private Refusal(string value) : base(value)
    {
    }

    public static readonly Refusal OverBudget = new("over_budget");

    public static readonly Refusal NoLimit = new("no_limit");

    public TResult Match<TResult>(Func<TResult> onOverBudget,
        Func<TResult> onNoLimit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OverBudget => onOverBudget(),
            _ when this == NoLimit => onNoLimit(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverBudget, Action onNoLimit, Action<string> otherwise)
    {
        if (this == OverBudget) onOverBudget();
        else if (this == NoLimit) onNoLimit();
        else otherwise(Value);
    }
}
