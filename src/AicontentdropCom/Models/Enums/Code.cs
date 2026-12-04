using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Stable machine-readable code. Branch on this, never on the message text.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code InvalidRequest = new("invalid_request");

    public static readonly Code InvalidJson = new("invalid_json");

    public static readonly Code PayloadTooLarge = new("payload_too_large");

    public static readonly Code Unauthorized = new("unauthorized");

    public static readonly Code Unauthenticated = new("unauthenticated");

    public static readonly Code InvalidClient = new("invalid_client");

    public static readonly Code Forbidden = new("forbidden");

    public static readonly Code NotFound = new("not_found");

    public static readonly Code UnknownEndpoint = new("unknown_endpoint");

    public static readonly Code UnknownModel = new("unknown_model");

    public static readonly Code MethodNotAllowed = new("method_not_allowed");

    public static readonly Code UnsupportedOperation = new("unsupported_operation");

    public static readonly Code UnsupportedIdentityType = new("unsupported_identity_type");

    public static readonly Code MissingQuery = new("missing_query");

    public static readonly Code IdempotencyConflict = new("idempotency_conflict");

    public static readonly Code InsufficientCredits = new("insufficient_credits");

    public static readonly Code SafetyRejected = new("safety_rejected");

    public static readonly Code RateLimited = new("rate_limited");

    public static readonly Code QueryTooLarge = new("query_too_large");

    public static readonly Code OperationFailed = new("operation_failed");

    public static readonly Code ProviderError = new("provider_error");

    public static readonly Code InternalError = new("internal_error");

    public TResult Match<TResult>(Func<TResult> onInvalidRequest,
        Func<TResult> onInvalidJson,
        Func<TResult> onPayloadTooLarge,
        Func<TResult> onUnauthorized,
        Func<TResult> onUnauthenticated,
        Func<TResult> onInvalidClient,
        Func<TResult> onForbidden,
        Func<TResult> onNotFound,
        Func<TResult> onUnknownEndpoint,
        Func<TResult> onUnknownModel,
        Func<TResult> onMethodNotAllowed,
        Func<TResult> onUnsupportedOperation,
        Func<TResult> onUnsupportedIdentityType,
        Func<TResult> onMissingQuery,
        Func<TResult> onIdempotencyConflict,
        Func<TResult> onInsufficientCredits,
        Func<TResult> onSafetyRejected,
        Func<TResult> onRateLimited,
        Func<TResult> onQueryTooLarge,
        Func<TResult> onOperationFailed,
        Func<TResult> onProviderError,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidRequest => onInvalidRequest(),
            _ when this == InvalidJson => onInvalidJson(),
            _ when this == PayloadTooLarge => onPayloadTooLarge(),
            _ when this == Unauthorized => onUnauthorized(),
            _ when this == Unauthenticated => onUnauthenticated(),
            _ when this == InvalidClient => onInvalidClient(),
            _ when this == Forbidden => onForbidden(),
            _ when this == NotFound => onNotFound(),
            _ when this == UnknownEndpoint => onUnknownEndpoint(),
            _ when this == UnknownModel => onUnknownModel(),
            _ when this == MethodNotAllowed => onMethodNotAllowed(),
            _ when this == UnsupportedOperation => onUnsupportedOperation(),
            _ when this == UnsupportedIdentityType => onUnsupportedIdentityType(),
            _ when this == MissingQuery => onMissingQuery(),
            _ when this == IdempotencyConflict => onIdempotencyConflict(),
            _ when this == InsufficientCredits => onInsufficientCredits(),
            _ when this == SafetyRejected => onSafetyRejected(),
            _ when this == RateLimited => onRateLimited(),
            _ when this == QueryTooLarge => onQueryTooLarge(),
            _ when this == OperationFailed => onOperationFailed(),
            _ when this == ProviderError => onProviderError(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidRequest,
        Action onInvalidJson,
        Action onPayloadTooLarge,
        Action onUnauthorized,
        Action onUnauthenticated,
        Action onInvalidClient,
        Action onForbidden,
        Action onNotFound,
        Action onUnknownEndpoint,
        Action onUnknownModel,
        Action onMethodNotAllowed,
        Action onUnsupportedOperation,
        Action onUnsupportedIdentityType,
        Action onMissingQuery,
        Action onIdempotencyConflict,
        Action onInsufficientCredits,
        Action onSafetyRejected,
        Action onRateLimited,
        Action onQueryTooLarge,
        Action onOperationFailed,
        Action onProviderError,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == InvalidRequest) onInvalidRequest();
        else if (this == InvalidJson) onInvalidJson();
        else if (this == PayloadTooLarge) onPayloadTooLarge();
        else if (this == Unauthorized) onUnauthorized();
        else if (this == Unauthenticated) onUnauthenticated();
        else if (this == InvalidClient) onInvalidClient();
        else if (this == Forbidden) onForbidden();
        else if (this == NotFound) onNotFound();
        else if (this == UnknownEndpoint) onUnknownEndpoint();
        else if (this == UnknownModel) onUnknownModel();
        else if (this == MethodNotAllowed) onMethodNotAllowed();
        else if (this == UnsupportedOperation) onUnsupportedOperation();
        else if (this == UnsupportedIdentityType) onUnsupportedIdentityType();
        else if (this == MissingQuery) onMissingQuery();
        else if (this == IdempotencyConflict) onIdempotencyConflict();
        else if (this == InsufficientCredits) onInsufficientCredits();
        else if (this == SafetyRejected) onSafetyRejected();
        else if (this == RateLimited) onRateLimited();
        else if (this == QueryTooLarge) onQueryTooLarge();
        else if (this == OperationFailed) onOperationFailed();
        else if (this == ProviderError) onProviderError();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
