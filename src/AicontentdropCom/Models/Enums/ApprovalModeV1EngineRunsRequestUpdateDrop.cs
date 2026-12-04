using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>confirm_each</c>, the mode this document describes: the drop stops for a decision before every step that charges credits.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovalModeV1EngineRunsRequestUpdateDrop>))]
public sealed class ApprovalModeV1EngineRunsRequestUpdateDrop : OpenStringEnum<ApprovalModeV1EngineRunsRequestUpdateDrop>
{
    private ApprovalModeV1EngineRunsRequestUpdateDrop(string value) : base(value)
    {
    }

    public static readonly ApprovalModeV1EngineRunsRequestUpdateDrop ConfirmEach = new("confirm_each");

    public TResult Match<TResult>(Func<TResult> onConfirmEach, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConfirmEach => onConfirmEach(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmEach, Action<string> otherwise)
    {
        if (this == ConfirmEach) onConfirmEach();
        else otherwise(Value);
    }
}
