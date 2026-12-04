using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>confirm_each</c>: the drop stops for a decision before every step that would charge credits. <c>autonomous</c>: its owner set it to start priced steps that fit <c>budgetCredits</c> without asking each time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovalMode>))]
public sealed class ApprovalMode : OpenStringEnum<ApprovalMode>
{
    private ApprovalMode(string value) : base(value)
    {
    }

    public static readonly ApprovalMode ConfirmEach = new("confirm_each");

    public static readonly ApprovalMode Autonomous = new("autonomous");

    public TResult Match<TResult>(Func<TResult> onConfirmEach,
        Func<TResult> onAutonomous,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConfirmEach => onConfirmEach(),
            _ when this == Autonomous => onAutonomous(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmEach, Action onAutonomous, Action<string> otherwise)
    {
        if (this == ConfirmEach) onConfirmEach();
        else if (this == Autonomous) onAutonomous();
        else otherwise(Value);
    }
}
