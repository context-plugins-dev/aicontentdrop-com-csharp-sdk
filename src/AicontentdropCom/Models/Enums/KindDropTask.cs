using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindDropTask>))]
public sealed class KindDropTask : OpenStringEnum<KindDropTask>
{
    private KindDropTask(string value) : base(value)
    {
    }

    public static readonly KindDropTask ResearchAds = new("research.ads");

    public static readonly KindDropTask ResearchDecode = new("research.decode");

    public static readonly KindDropTask ConceptAngles = new("concept.angles");

    public static readonly KindDropTask PlanStoryboard = new("plan.storyboard");

    public static readonly KindDropTask PlanBoard = new("plan.board");

    public static readonly KindDropTask ProduceVideo = new("produce.video");

    public static readonly KindDropTask ProduceImage = new("produce.image");

    public static readonly KindDropTask ProduceAd = new("produce.ad");

    public static readonly KindDropTask ProduceUgc = new("produce.ugc");

    public static readonly KindDropTask ProduceAvatar = new("produce.avatar");

    public static readonly KindDropTask AssembleTimeline = new("assemble.timeline");

    public static readonly KindDropTask DistributeSchedule = new("distribute.schedule");

    public static readonly KindDropTask ProduceDrama = new("produce.drama");

    public static readonly KindDropTask AnalyzeReference = new("analyze.reference");

    public static readonly KindDropTask PlanShotlist = new("plan.shotlist");

    public static readonly KindDropTask ProduceRecreate = new("produce.recreate");

    public TResult Match<TResult>(Func<TResult> onResearchAds,
        Func<TResult> onResearchDecode,
        Func<TResult> onConceptAngles,
        Func<TResult> onPlanStoryboard,
        Func<TResult> onPlanBoard,
        Func<TResult> onProduceVideo,
        Func<TResult> onProduceImage,
        Func<TResult> onProduceAd,
        Func<TResult> onProduceUgc,
        Func<TResult> onProduceAvatar,
        Func<TResult> onAssembleTimeline,
        Func<TResult> onDistributeSchedule,
        Func<TResult> onProduceDrama,
        Func<TResult> onAnalyzeReference,
        Func<TResult> onPlanShotlist,
        Func<TResult> onProduceRecreate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResearchAds => onResearchAds(),
            _ when this == ResearchDecode => onResearchDecode(),
            _ when this == ConceptAngles => onConceptAngles(),
            _ when this == PlanStoryboard => onPlanStoryboard(),
            _ when this == PlanBoard => onPlanBoard(),
            _ when this == ProduceVideo => onProduceVideo(),
            _ when this == ProduceImage => onProduceImage(),
            _ when this == ProduceAd => onProduceAd(),
            _ when this == ProduceUgc => onProduceUgc(),
            _ when this == ProduceAvatar => onProduceAvatar(),
            _ when this == AssembleTimeline => onAssembleTimeline(),
            _ when this == DistributeSchedule => onDistributeSchedule(),
            _ when this == ProduceDrama => onProduceDrama(),
            _ when this == AnalyzeReference => onAnalyzeReference(),
            _ when this == PlanShotlist => onPlanShotlist(),
            _ when this == ProduceRecreate => onProduceRecreate(),
            _ => otherwise(Value)
        };

    public void Match(Action onResearchAds,
        Action onResearchDecode,
        Action onConceptAngles,
        Action onPlanStoryboard,
        Action onPlanBoard,
        Action onProduceVideo,
        Action onProduceImage,
        Action onProduceAd,
        Action onProduceUgc,
        Action onProduceAvatar,
        Action onAssembleTimeline,
        Action onDistributeSchedule,
        Action onProduceDrama,
        Action onAnalyzeReference,
        Action onPlanShotlist,
        Action onProduceRecreate,
        Action<string> otherwise)
    {
        if (this == ResearchAds) onResearchAds();
        else if (this == ResearchDecode) onResearchDecode();
        else if (this == ConceptAngles) onConceptAngles();
        else if (this == PlanStoryboard) onPlanStoryboard();
        else if (this == PlanBoard) onPlanBoard();
        else if (this == ProduceVideo) onProduceVideo();
        else if (this == ProduceImage) onProduceImage();
        else if (this == ProduceAd) onProduceAd();
        else if (this == ProduceUgc) onProduceUgc();
        else if (this == ProduceAvatar) onProduceAvatar();
        else if (this == AssembleTimeline) onAssembleTimeline();
        else if (this == DistributeSchedule) onDistributeSchedule();
        else if (this == ProduceDrama) onProduceDrama();
        else if (this == AnalyzeReference) onAnalyzeReference();
        else if (this == PlanShotlist) onPlanShotlist();
        else if (this == ProduceRecreate) onProduceRecreate();
        else otherwise(Value);
    }
}
