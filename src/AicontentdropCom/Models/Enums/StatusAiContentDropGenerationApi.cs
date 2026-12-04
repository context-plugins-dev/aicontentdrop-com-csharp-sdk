using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAiContentDropGenerationApi>))]
public sealed class StatusAiContentDropGenerationApi : OpenStringEnum<StatusAiContentDropGenerationApi>
{
    private StatusAiContentDropGenerationApi(string value) : base(value)
    {
    }

    public static readonly StatusAiContentDropGenerationApi Generating = new("generating");

    public static readonly StatusAiContentDropGenerationApi Completed = new("completed");

    public static readonly StatusAiContentDropGenerationApi Failed = new("failed");

    public static readonly StatusAiContentDropGenerationApi Timeout = new("timeout");

    public TResult Match<TResult>(Func<TResult> onGenerating,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Generating => onGenerating(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Timeout => onTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onGenerating,
        Action onCompleted,
        Action onFailed,
        Action onTimeout,
        Action<string> otherwise)
    {
        if (this == Generating) onGenerating();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Timeout) onTimeout();
        else otherwise(Value);
    }
}
