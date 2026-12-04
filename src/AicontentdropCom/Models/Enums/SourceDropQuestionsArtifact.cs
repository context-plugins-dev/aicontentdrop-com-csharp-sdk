using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>intake</c> when the brief itself was unsettled; <c>turn</c> when a planning turn asked.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceDropQuestionsArtifact>))]
public sealed class SourceDropQuestionsArtifact : OpenStringEnum<SourceDropQuestionsArtifact>
{
    private SourceDropQuestionsArtifact(string value) : base(value)
    {
    }

    public static readonly SourceDropQuestionsArtifact Turn = new("turn");

    public static readonly SourceDropQuestionsArtifact Intake = new("intake");

    public TResult Match<TResult>(Func<TResult> onTurn, Func<TResult> onIntake, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Turn => onTurn(),
            _ when this == Intake => onIntake(),
            _ => otherwise(Value)
        };

    public void Match(Action onTurn, Action onIntake, Action<string> otherwise)
    {
        if (this == Turn) onTurn();
        else if (this == Intake) onIntake();
        else otherwise(Value);
    }
}
