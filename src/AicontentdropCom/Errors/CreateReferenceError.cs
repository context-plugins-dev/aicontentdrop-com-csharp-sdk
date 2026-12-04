using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;
using AicontentdropCom.Models.AnyOf;

namespace AicontentdropCom.Errors;

public sealed class CreateReferenceError : ApiError
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<DropNotFound> _dropNotFoundValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<ReferenceError> _referenceErrorValue;

    private readonly Optional<V1EngineReferencesResponse> _v1EngineReferencesResponseValue;

    private readonly Optional<V1EngineReferencesResponseCreateReference> _v1EngineReferencesResponseCreateReferenceValue;

    private CreateReferenceError(Optional<DropError> dropErrorValue,
        Optional<DropNotFound> dropNotFoundValue,
        Optional<Error> errorValue,
        Optional<ReferenceError> referenceErrorValue,
        Optional<V1EngineReferencesResponse> v1EngineReferencesResponseValue,
        Optional<V1EngineReferencesResponseCreateReference> v1EngineReferencesResponseCreateReferenceValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dropErrorValue = dropErrorValue;
        _dropNotFoundValue = dropNotFoundValue;
        _errorValue = errorValue;
        _referenceErrorValue = referenceErrorValue;
        _v1EngineReferencesResponseValue = v1EngineReferencesResponseValue;
        _v1EngineReferencesResponseCreateReferenceValue = v1EngineReferencesResponseCreateReferenceValue;
    }

    private static CreateReferenceError AsDropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default, default, default, default, default);

    private static CreateReferenceError AsDropNotFound(DropNotFound value) =>
        new(default, Optional<DropNotFound>.Some(value), default, default, default, default, default);

    private static CreateReferenceError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default, default, default, default);

    private static CreateReferenceError AsReferenceError(ReferenceError value) =>
        new(default, default, default, Optional<ReferenceError>.Some(value), default, default, default);

    private static CreateReferenceError AsV1EngineReferencesResponse(V1EngineReferencesResponse value) =>
        new(default, default, default, default, Optional<V1EngineReferencesResponse>.Some(value), default, default);

    private static CreateReferenceError AsV1EngineReferencesResponseCreateReference(V1EngineReferencesResponseCreateReference value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<V1EngineReferencesResponseCreateReference>.Some(value),
            default);

    private static CreateReferenceError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value) =>
        _dropNotFoundValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value) =>
        _referenceErrorValue.TryGetValue(out value);

    public bool TryGetV1EngineReferencesResponse([NotNullWhen(true)] out V1EngineReferencesResponse? value) =>
        _v1EngineReferencesResponseValue.TryGetValue(out value);

    public bool TryGetV1EngineReferencesResponseCreateReference([NotNullWhen(true)] out V1EngineReferencesResponseCreateReference? value) =>
        _v1EngineReferencesResponseCreateReferenceValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<DropNotFound, TResult> onDropNotFound,
        Func<Error, TResult> onError,
        Func<ReferenceError, TResult> onReferenceError,
        Func<V1EngineReferencesResponse, TResult> onV1EngineReferencesResponse,
        Func<V1EngineReferencesResponseCreateReference, TResult> onV1EngineReferencesResponseCreateReference,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetDropNotFound(out var dropNotFoundValue) => onDropNotFound(dropNotFoundValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetReferenceError(out var referenceErrorValue) => onReferenceError(referenceErrorValue),
            _ when TryGetV1EngineReferencesResponse(
                out var v1EngineReferencesResponseValue) => onV1EngineReferencesResponse(
                v1EngineReferencesResponseValue),
            _ when TryGetV1EngineReferencesResponseCreateReference(
                out var v1EngineReferencesResponseCreateReferenceValue) => onV1EngineReferencesResponseCreateReference(
                v1EngineReferencesResponseCreateReferenceValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateReferenceError)} holds no value.")
        };

    public void Match(Action<DropError> onDropError,
        Action<DropNotFound> onDropNotFound,
        Action<Error> onError,
        Action<ReferenceError> onReferenceError,
        Action<V1EngineReferencesResponse> onV1EngineReferencesResponse,
        Action<V1EngineReferencesResponseCreateReference> onV1EngineReferencesResponseCreateReference,
        Action<RawError> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetDropNotFound(out var dropNotFoundValue)) onDropNotFound(dropNotFoundValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetReferenceError(out var referenceErrorValue)) onReferenceError(referenceErrorValue);
        else if (TryGetV1EngineReferencesResponse(
            out var v1EngineReferencesResponseValue)) onV1EngineReferencesResponse(v1EngineReferencesResponseValue);
        else if (TryGetV1EngineReferencesResponseCreateReference(
            out var v1EngineReferencesResponseCreateReferenceValue)) onV1EngineReferencesResponseCreateReference(
            v1EngineReferencesResponseCreateReferenceValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateReferenceError)} holds no value.");
    }

    private static Task<CreateReferenceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<V1EngineReferencesResponse>().As(AsV1EngineReferencesResponse),
            401 => response.Json<Error>().As(AsError),
            403 or 408 or 413 or 415 or 503 => response.Json<ReferenceError>().As(AsReferenceError),
            404 => response.Json<DropNotFound>().As(AsDropNotFound),
            429 => response.Json<V1EngineReferencesResponseCreateReference>().As(
                AsV1EngineReferencesResponseCreateReference),
            500 => response.Json<DropError>().As(AsDropError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateReferenceError> Response { get; } = new(Create);
}
