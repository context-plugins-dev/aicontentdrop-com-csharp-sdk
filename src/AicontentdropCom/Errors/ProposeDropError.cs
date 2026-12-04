using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;
using AicontentdropCom.Models.AnyOf;

namespace AicontentdropCom.Errors;

public sealed class ProposeDropError : ApiError
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<DropNotFound> _dropNotFoundValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<V1EngineRunsProposeResponse> _v1EngineRunsProposeResponseValue;

    private ProposeDropError(Optional<DropError> dropErrorValue,
        Optional<DropNotFound> dropNotFoundValue,
        Optional<Error> errorValue,
        Optional<V1EngineRunsProposeResponse> v1EngineRunsProposeResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dropErrorValue = dropErrorValue;
        _dropNotFoundValue = dropNotFoundValue;
        _errorValue = errorValue;
        _v1EngineRunsProposeResponseValue = v1EngineRunsProposeResponseValue;
    }

    private static ProposeDropError AsDropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default, default, default);

    private static ProposeDropError AsDropNotFound(DropNotFound value) =>
        new(default, Optional<DropNotFound>.Some(value), default, default, default);

    private static ProposeDropError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default, default);

    private static ProposeDropError AsV1EngineRunsProposeResponse(V1EngineRunsProposeResponse value) =>
        new(default, default, default, Optional<V1EngineRunsProposeResponse>.Some(value), default);

    private static ProposeDropError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value) =>
        _dropNotFoundValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetV1EngineRunsProposeResponse([NotNullWhen(true)] out V1EngineRunsProposeResponse? value) =>
        _v1EngineRunsProposeResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<DropNotFound, TResult> onDropNotFound,
        Func<Error, TResult> onError,
        Func<V1EngineRunsProposeResponse, TResult> onV1EngineRunsProposeResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetDropNotFound(out var dropNotFoundValue) => onDropNotFound(dropNotFoundValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetV1EngineRunsProposeResponse(
                out var v1EngineRunsProposeResponseValue) => onV1EngineRunsProposeResponse(
                v1EngineRunsProposeResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ProposeDropError)} holds no value.")
        };

    public void Match(Action<DropError> onDropError,
        Action<DropNotFound> onDropNotFound,
        Action<Error> onError,
        Action<V1EngineRunsProposeResponse> onV1EngineRunsProposeResponse,
        Action<RawError> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetDropNotFound(out var dropNotFoundValue)) onDropNotFound(dropNotFoundValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetV1EngineRunsProposeResponse(
            out var v1EngineRunsProposeResponseValue)) onV1EngineRunsProposeResponse(v1EngineRunsProposeResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ProposeDropError)} holds no value.");
    }

    private static Task<ProposeDropError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 422 or 500 or 503 => response.Json<DropError>().As(AsDropError),
            401 => response.Json<Error>().As(AsError),
            404 => response.Json<DropNotFound>().As(AsDropNotFound),
            429 => response.Json<V1EngineRunsProposeResponse>().As(AsV1EngineRunsProposeResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ProposeDropError> Response { get; } = new(Create);
}
