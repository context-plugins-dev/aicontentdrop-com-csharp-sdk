using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Sets the mode when this call starts a new drop; ignored on an existing one. <c>confirm_each</c>, the mode this document describes, stops for a decision before every step that charges credits; omit it to get it.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApprovalModeV1EngineChatRequest>))]
public sealed class ApprovalModeV1EngineChatRequest : OpenStringEnum<ApprovalModeV1EngineChatRequest>
{
    private ApprovalModeV1EngineChatRequest(string value) : base(value)
    {
    }

    public static readonly ApprovalModeV1EngineChatRequest ConfirmEach = new("confirm_each");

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
