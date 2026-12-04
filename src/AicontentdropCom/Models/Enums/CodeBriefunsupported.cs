using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// The machine-readable reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeBriefunsupported>))]
public sealed class CodeBriefunsupported : OpenStringEnum<CodeBriefunsupported>
{
    private CodeBriefunsupported(string value) : base(value)
    {
    }

    public static readonly CodeBriefunsupported InvalidRequest = new("INVALID_REQUEST");

    public static readonly CodeBriefunsupported BriefUnsupported = new("BRIEF_UNSUPPORTED");

    public static readonly CodeBriefunsupported NotFound = new("NOT_FOUND");

    public static readonly CodeBriefunsupported RunBusy = new("RUN_BUSY");

    public static readonly CodeBriefunsupported RunFinished = new("RUN_FINISHED");

    public static readonly CodeBriefunsupported TaskNotAwaitingApproval = new("TASK_NOT_AWAITING_APPROVAL");

    public static readonly CodeBriefunsupported QuoteMismatch = new("QUOTE_MISMATCH");

    public static readonly CodeBriefunsupported QuoteUnknown = new("QUOTE_UNKNOWN");

    public static readonly CodeBriefunsupported QuoteExpired = new("QUOTE_EXPIRED");

    public static readonly CodeBriefunsupported RevisionConflict = new("REVISION_CONFLICT");

    public static readonly CodeBriefunsupported EngineUnavailable = new("ENGINE_UNAVAILABLE");

    public static readonly CodeBriefunsupported TurnFailed = new("TURN_FAILED");

    public static readonly CodeBriefunsupported InternalError = new("INTERNAL_ERROR");

    public static readonly CodeBriefunsupported InvalidUrl = new("INVALID_URL");

    public static readonly CodeBriefunsupported RateLimited = new("RATE_LIMITED");

    public static readonly CodeBriefunsupported UnreadablePage = new("UNREADABLE_PAGE");

    public static readonly CodeBriefunsupported Unavailable = new("UNAVAILABLE");

    public static readonly CodeBriefunsupported NoBrief = new("NO_BRIEF");

    public static readonly CodeBriefunsupported ActionUnavailable = new("ACTION_UNAVAILABLE");

    public static readonly CodeBriefunsupported ArtifactNotFound = new("ARTIFACT_NOT_FOUND");

    public static readonly CodeBriefunsupported RunStopped = new("RUN_STOPPED");

    public static readonly CodeBriefunsupported InsufficientScope = new("INSUFFICIENT_SCOPE");

    public static readonly CodeBriefunsupported RunLimitRequired = new("RUN_LIMIT_REQUIRED");

    public static readonly CodeBriefunsupported PlanRequired = new("PLAN_REQUIRED");

    public static readonly CodeBriefunsupported DailyLimit = new("DAILY_LIMIT");

    public static readonly CodeBriefunsupported SandboxUnsupported = new("SANDBOX_UNSUPPORTED");

    public static readonly CodeBriefunsupported CanvasNotFound = new("CANVAS_NOT_FOUND");

    public static readonly CodeBriefunsupported EpisodeInProgress = new("EPISODE_IN_PROGRESS");

    public static readonly CodeBriefunsupported RecreationInProgress = new("RECREATION_IN_PROGRESS");

    public static readonly CodeBriefunsupported KeptPriceLapsed = new("KEPT_PRICE_LAPSED");

    public static readonly CodeBriefunsupported StopBusy = new("STOP_BUSY");

    public TResult Match<TResult>(Func<TResult> onInvalidRequest,
        Func<TResult> onBriefUnsupported,
        Func<TResult> onNotFound,
        Func<TResult> onRunBusy,
        Func<TResult> onRunFinished,
        Func<TResult> onTaskNotAwaitingApproval,
        Func<TResult> onQuoteMismatch,
        Func<TResult> onQuoteUnknown,
        Func<TResult> onQuoteExpired,
        Func<TResult> onRevisionConflict,
        Func<TResult> onEngineUnavailable,
        Func<TResult> onTurnFailed,
        Func<TResult> onInternalError,
        Func<TResult> onInvalidUrl,
        Func<TResult> onRateLimited,
        Func<TResult> onUnreadablePage,
        Func<TResult> onUnavailable,
        Func<TResult> onNoBrief,
        Func<TResult> onActionUnavailable,
        Func<TResult> onArtifactNotFound,
        Func<TResult> onRunStopped,
        Func<TResult> onInsufficientScope,
        Func<TResult> onRunLimitRequired,
        Func<TResult> onPlanRequired,
        Func<TResult> onDailyLimit,
        Func<TResult> onSandboxUnsupported,
        Func<TResult> onCanvasNotFound,
        Func<TResult> onEpisodeInProgress,
        Func<TResult> onRecreationInProgress,
        Func<TResult> onKeptPriceLapsed,
        Func<TResult> onStopBusy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidRequest => onInvalidRequest(),
            _ when this == BriefUnsupported => onBriefUnsupported(),
            _ when this == NotFound => onNotFound(),
            _ when this == RunBusy => onRunBusy(),
            _ when this == RunFinished => onRunFinished(),
            _ when this == TaskNotAwaitingApproval => onTaskNotAwaitingApproval(),
            _ when this == QuoteMismatch => onQuoteMismatch(),
            _ when this == QuoteUnknown => onQuoteUnknown(),
            _ when this == QuoteExpired => onQuoteExpired(),
            _ when this == RevisionConflict => onRevisionConflict(),
            _ when this == EngineUnavailable => onEngineUnavailable(),
            _ when this == TurnFailed => onTurnFailed(),
            _ when this == InternalError => onInternalError(),
            _ when this == InvalidUrl => onInvalidUrl(),
            _ when this == RateLimited => onRateLimited(),
            _ when this == UnreadablePage => onUnreadablePage(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == NoBrief => onNoBrief(),
            _ when this == ActionUnavailable => onActionUnavailable(),
            _ when this == ArtifactNotFound => onArtifactNotFound(),
            _ when this == RunStopped => onRunStopped(),
            _ when this == InsufficientScope => onInsufficientScope(),
            _ when this == RunLimitRequired => onRunLimitRequired(),
            _ when this == PlanRequired => onPlanRequired(),
            _ when this == DailyLimit => onDailyLimit(),
            _ when this == SandboxUnsupported => onSandboxUnsupported(),
            _ when this == CanvasNotFound => onCanvasNotFound(),
            _ when this == EpisodeInProgress => onEpisodeInProgress(),
            _ when this == RecreationInProgress => onRecreationInProgress(),
            _ when this == KeptPriceLapsed => onKeptPriceLapsed(),
            _ when this == StopBusy => onStopBusy(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidRequest,
        Action onBriefUnsupported,
        Action onNotFound,
        Action onRunBusy,
        Action onRunFinished,
        Action onTaskNotAwaitingApproval,
        Action onQuoteMismatch,
        Action onQuoteUnknown,
        Action onQuoteExpired,
        Action onRevisionConflict,
        Action onEngineUnavailable,
        Action onTurnFailed,
        Action onInternalError,
        Action onInvalidUrl,
        Action onRateLimited,
        Action onUnreadablePage,
        Action onUnavailable,
        Action onNoBrief,
        Action onActionUnavailable,
        Action onArtifactNotFound,
        Action onRunStopped,
        Action onInsufficientScope,
        Action onRunLimitRequired,
        Action onPlanRequired,
        Action onDailyLimit,
        Action onSandboxUnsupported,
        Action onCanvasNotFound,
        Action onEpisodeInProgress,
        Action onRecreationInProgress,
        Action onKeptPriceLapsed,
        Action onStopBusy,
        Action<string> otherwise)
    {
        if (this == InvalidRequest) onInvalidRequest();
        else if (this == BriefUnsupported) onBriefUnsupported();
        else if (this == NotFound) onNotFound();
        else if (this == RunBusy) onRunBusy();
        else if (this == RunFinished) onRunFinished();
        else if (this == TaskNotAwaitingApproval) onTaskNotAwaitingApproval();
        else if (this == QuoteMismatch) onQuoteMismatch();
        else if (this == QuoteUnknown) onQuoteUnknown();
        else if (this == QuoteExpired) onQuoteExpired();
        else if (this == RevisionConflict) onRevisionConflict();
        else if (this == EngineUnavailable) onEngineUnavailable();
        else if (this == TurnFailed) onTurnFailed();
        else if (this == InternalError) onInternalError();
        else if (this == InvalidUrl) onInvalidUrl();
        else if (this == RateLimited) onRateLimited();
        else if (this == UnreadablePage) onUnreadablePage();
        else if (this == Unavailable) onUnavailable();
        else if (this == NoBrief) onNoBrief();
        else if (this == ActionUnavailable) onActionUnavailable();
        else if (this == ArtifactNotFound) onArtifactNotFound();
        else if (this == RunStopped) onRunStopped();
        else if (this == InsufficientScope) onInsufficientScope();
        else if (this == RunLimitRequired) onRunLimitRequired();
        else if (this == PlanRequired) onPlanRequired();
        else if (this == DailyLimit) onDailyLimit();
        else if (this == SandboxUnsupported) onSandboxUnsupported();
        else if (this == CanvasNotFound) onCanvasNotFound();
        else if (this == EpisodeInProgress) onEpisodeInProgress();
        else if (this == RecreationInProgress) onRecreationInProgress();
        else if (this == KeptPriceLapsed) onKeptPriceLapsed();
        else if (this == StopBusy) onStopBusy();
        else otherwise(Value);
    }
}
