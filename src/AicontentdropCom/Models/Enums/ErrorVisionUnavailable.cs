using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ErrorVisionUnavailable>))]
public sealed class ErrorVisionUnavailable : OpenStringEnum<ErrorVisionUnavailable>
{
    private ErrorVisionUnavailable(string value) : base(value)
    {
    }

    public static readonly ErrorVisionUnavailable VisionUnavailable = new("vision_unavailable");

    public static readonly ErrorVisionUnavailable AnalysisCap = new("analysis_cap");

    public static readonly ErrorVisionUnavailable RightsRequired = new("rights_required");

    public static readonly ErrorVisionUnavailable BadRequest = new("bad_request");

    public static readonly ErrorVisionUnavailable BadUpload = new("bad_upload");

    public static readonly ErrorVisionUnavailable BadUrl = new("bad_url");

    public static readonly ErrorVisionUnavailable FetchFailed = new("fetch_failed");

    public static readonly ErrorVisionUnavailable ReferenceUnreadable = new("reference_unreadable");

    public static readonly ErrorVisionUnavailable TooLarge = new("too_large");

    public static readonly ErrorVisionUnavailable UnsupportedType = new("unsupported_type");

    public static readonly ErrorVisionUnavailable ReferenceStorageUnavailable = new("reference_storage_unavailable");

    public static readonly ErrorVisionUnavailable ReferenceBusy = new("reference_busy");

    public static readonly ErrorVisionUnavailable InsufficientScope = new("insufficient_scope");

    public static readonly ErrorVisionUnavailable UploadTimeout = new("upload_timeout");

    public TResult Match<TResult>(Func<TResult> onVisionUnavailable,
        Func<TResult> onAnalysisCap,
        Func<TResult> onRightsRequired,
        Func<TResult> onBadRequest,
        Func<TResult> onBadUpload,
        Func<TResult> onBadUrl,
        Func<TResult> onFetchFailed,
        Func<TResult> onReferenceUnreadable,
        Func<TResult> onTooLarge,
        Func<TResult> onUnsupportedType,
        Func<TResult> onReferenceStorageUnavailable,
        Func<TResult> onReferenceBusy,
        Func<TResult> onInsufficientScope,
        Func<TResult> onUploadTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VisionUnavailable => onVisionUnavailable(),
            _ when this == AnalysisCap => onAnalysisCap(),
            _ when this == RightsRequired => onRightsRequired(),
            _ when this == BadRequest => onBadRequest(),
            _ when this == BadUpload => onBadUpload(),
            _ when this == BadUrl => onBadUrl(),
            _ when this == FetchFailed => onFetchFailed(),
            _ when this == ReferenceUnreadable => onReferenceUnreadable(),
            _ when this == TooLarge => onTooLarge(),
            _ when this == UnsupportedType => onUnsupportedType(),
            _ when this == ReferenceStorageUnavailable => onReferenceStorageUnavailable(),
            _ when this == ReferenceBusy => onReferenceBusy(),
            _ when this == InsufficientScope => onInsufficientScope(),
            _ when this == UploadTimeout => onUploadTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onVisionUnavailable,
        Action onAnalysisCap,
        Action onRightsRequired,
        Action onBadRequest,
        Action onBadUpload,
        Action onBadUrl,
        Action onFetchFailed,
        Action onReferenceUnreadable,
        Action onTooLarge,
        Action onUnsupportedType,
        Action onReferenceStorageUnavailable,
        Action onReferenceBusy,
        Action onInsufficientScope,
        Action onUploadTimeout,
        Action<string> otherwise)
    {
        if (this == VisionUnavailable) onVisionUnavailable();
        else if (this == AnalysisCap) onAnalysisCap();
        else if (this == RightsRequired) onRightsRequired();
        else if (this == BadRequest) onBadRequest();
        else if (this == BadUpload) onBadUpload();
        else if (this == BadUrl) onBadUrl();
        else if (this == FetchFailed) onFetchFailed();
        else if (this == ReferenceUnreadable) onReferenceUnreadable();
        else if (this == TooLarge) onTooLarge();
        else if (this == UnsupportedType) onUnsupportedType();
        else if (this == ReferenceStorageUnavailable) onReferenceStorageUnavailable();
        else if (this == ReferenceBusy) onReferenceBusy();
        else if (this == InsufficientScope) onInsufficientScope();
        else if (this == UploadTimeout) onUploadTimeout();
        else otherwise(Value);
    }
}
