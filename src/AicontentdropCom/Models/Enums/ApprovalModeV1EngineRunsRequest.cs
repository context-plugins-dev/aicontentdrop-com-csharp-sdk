using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>confirm_each</c>, the default and the mode this document describes: the drop stops for a decision before every step that charges credits. Omit it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovalModeV1EngineRunsRequest>))]
public sealed class ApprovalModeV1EngineRunsRequest : OpenStringEnum<ApprovalModeV1EngineRunsRequest>
{
    private ApprovalModeV1EngineRunsRequest(string value) : base(value)
    {
    }

    public static readonly ApprovalModeV1EngineRunsRequest ConfirmEach = new("confirm_each");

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
