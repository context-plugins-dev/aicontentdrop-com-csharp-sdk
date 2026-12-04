using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;
using AicontentdropCom.Models.AnyOf;

namespace AicontentdropCom.Errors;

public sealed class AnalyzeReferenceError : ApiError
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<DropNotFound> _dropNotFoundValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<ReferenceError> _referenceErrorValue;

    private readonly Optional<V1EngineAnalyzeResponse> _v1EngineAnalyzeResponseValue;

    private readonly Optional<V1EngineAnalyzeResponseAnalyzeReference> _v1EngineAnalyzeResponseAnalyzeReferenceValue;

    private AnalyzeReferenceError(Optional<DropError> dropErrorValue,
        Optional<DropNotFound> dropNotFoundValue,
        Optional<Error> errorValue,
        Optional<ReferenceError> referenceErrorValue,
        Optional<V1EngineAnalyzeResponse> v1EngineAnalyzeResponseValue,
        Optional<V1EngineAnalyzeResponseAnalyzeReference> v1EngineAnalyzeResponseAnalyzeReferenceValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dropErrorValue = dropErrorValue;
        _dropNotFoundValue = dropNotFoundValue;
        _errorValue = errorValue;
        _referenceErrorValue = referenceErrorValue;
        _v1EngineAnalyzeResponseValue = v1EngineAnalyzeResponseValue;
        _v1EngineAnalyzeResponseAnalyzeReferenceValue = v1EngineAnalyzeResponseAnalyzeReferenceValue;
    }

    private static AnalyzeReferenceError AsDropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default, default, default, default, default);

    private static AnalyzeReferenceError AsDropNotFound(DropNotFound value) =>
        new(default, Optional<DropNotFound>.Some(value), default, default, default, default, default);

    private static AnalyzeReferenceError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default, default, default, default);

    private static AnalyzeReferenceError AsReferenceError(ReferenceError value) =>
        new(default, default, default, Optional<ReferenceError>.Some(value), default, default, default);

    private static AnalyzeReferenceError AsV1EngineAnalyzeResponse(V1EngineAnalyzeResponse value) =>
        new(default, default, default, default, Optional<V1EngineAnalyzeResponse>.Some(value), default, default);

    private static AnalyzeReferenceError AsV1EngineAnalyzeResponseAnalyzeReference(V1EngineAnalyzeResponseAnalyzeReference value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<V1EngineAnalyzeResponseAnalyzeReference>.Some(value),
            default);

    private static AnalyzeReferenceError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value) =>
        _dropNotFoundValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value) =>
        _referenceErrorValue.TryGetValue(out value);

    public bool TryGetV1EngineAnalyzeResponse([NotNullWhen(true)] out V1EngineAnalyzeResponse? value) =>
        _v1EngineAnalyzeResponseValue.TryGetValue(out value);

    public bool TryGetV1EngineAnalyzeResponseAnalyzeReference([NotNullWhen(true)] out V1EngineAnalyzeResponseAnalyzeReference? value) =>
        _v1EngineAnalyzeResponseAnalyzeReferenceValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<DropNotFound, TResult> onDropNotFound,
        Func<Error, TResult> onError,
        Func<ReferenceError, TResult> onReferenceError,
        Func<V1EngineAnalyzeResponse, TResult> onV1EngineAnalyzeResponse,
        Func<V1EngineAnalyzeResponseAnalyzeReference, TResult> onV1EngineAnalyzeResponseAnalyzeReference,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetDropNotFound(out var dropNotFoundValue) => onDropNotFound(dropNotFoundValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetReferenceError(out var referenceErrorValue) => onReferenceError(referenceErrorValue),
            _ when TryGetV1EngineAnalyzeResponse(out var v1EngineAnalyzeResponseValue) => onV1EngineAnalyzeResponse(
                v1EngineAnalyzeResponseValue),
            _ when TryGetV1EngineAnalyzeResponseAnalyzeReference(
                out var v1EngineAnalyzeResponseAnalyzeReferenceValue) => onV1EngineAnalyzeResponseAnalyzeReference(
                v1EngineAnalyzeResponseAnalyzeReferenceValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AnalyzeReferenceError)} holds no value.")
        };

    public void Match(Action<DropError> onDropError,
        Action<DropNotFound> onDropNotFound,
        Action<Error> onError,
        Action<ReferenceError> onReferenceError,
        Action<V1EngineAnalyzeResponse> onV1EngineAnalyzeResponse,
        Action<V1EngineAnalyzeResponseAnalyzeReference> onV1EngineAnalyzeResponseAnalyzeReference,
        Action<RawError> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetDropNotFound(out var dropNotFoundValue)) onDropNotFound(dropNotFoundValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetReferenceError(out var referenceErrorValue)) onReferenceError(referenceErrorValue);
        else if (TryGetV1EngineAnalyzeResponse(out var v1EngineAnalyzeResponseValue)) onV1EngineAnalyzeResponse(
            v1EngineAnalyzeResponseValue);
        else if (TryGetV1EngineAnalyzeResponseAnalyzeReference(
            out var v1EngineAnalyzeResponseAnalyzeReferenceValue)) onV1EngineAnalyzeResponseAnalyzeReference(
            v1EngineAnalyzeResponseAnalyzeReferenceValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AnalyzeReferenceError)} holds no value.");
    }

    private static Task<AnalyzeReferenceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<V1EngineAnalyzeResponse>().As(AsV1EngineAnalyzeResponse),
            401 => response.Json<Error>().As(AsError),
            403 or 408 or 413 or 415 or 503 => response.Json<ReferenceError>().As(AsReferenceError),
            404 => response.Json<DropNotFound>().As(AsDropNotFound),
            429 => response.Json<V1EngineAnalyzeResponseAnalyzeReference>().As(
                AsV1EngineAnalyzeResponseAnalyzeReference),
            500 => response.Json<DropError>().As(AsDropError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AnalyzeReferenceError> Response { get; } = new(Create);
}
