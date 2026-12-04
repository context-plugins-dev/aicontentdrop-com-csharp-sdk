using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Phase>))]
public sealed class Phase : OpenStringEnum<Phase>
{
    private Phase(string value) : base(value)
    {
    }

    public static readonly Phase Intake = new("intake");

    public static readonly Phase Research = new("research");

    public static readonly Phase Concept = new("concept");

    public static readonly Phase Plan = new("plan");

    public static readonly Phase Produce = new("produce");

    public static readonly Phase Assemble = new("assemble");

    public static readonly Phase Distribute = new("distribute");

    public static readonly Phase Done = new("done");

    public TResult Match<TResult>(Func<TResult> onIntake,
        Func<TResult> onResearch,
        Func<TResult> onConcept,
        Func<TResult> onPlan,
        Func<TResult> onProduce,
        Func<TResult> onAssemble,
        Func<TResult> onDistribute,
        Func<TResult> onDone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Intake => onIntake(),
            _ when this == Research => onResearch(),
            _ when this == Concept => onConcept(),
            _ when this == Plan => onPlan(),
            _ when this == Produce => onProduce(),
            _ when this == Assemble => onAssemble(),
            _ when this == Distribute => onDistribute(),
            _ when this == Done => onDone(),
            _ => otherwise(Value)
        };

    public void Match(Action onIntake,
        Action onResearch,
        Action onConcept,
        Action onPlan,
        Action onProduce,
        Action onAssemble,
        Action onDistribute,
        Action onDone,
        Action<string> otherwise)
    {
        if (this == Intake) onIntake();
        else if (this == Research) onResearch();
        else if (this == Concept) onConcept();
        else if (this == Plan) onPlan();
        else if (this == Produce) onProduce();
        else if (this == Assemble) onAssemble();
        else if (this == Distribute) onDistribute();
        else if (this == Done) onDone();
        else otherwise(Value);
    }
}
