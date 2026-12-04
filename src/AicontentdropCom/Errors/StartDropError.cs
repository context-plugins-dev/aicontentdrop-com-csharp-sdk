using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;
using AicontentdropCom.Models.AnyOf;

namespace AicontentdropCom.Errors;

public sealed class StartDropError : ApiError
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<DropNotFound> _dropNotFoundValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<V1EngineRunsResponse> _v1EngineRunsResponseValue;

    private StartDropError(Optional<DropError> dropErrorValue,
        Optional<DropNotFound> dropNotFoundValue,
        Optional<Error> errorValue,
        Optional<V1EngineRunsResponse> v1EngineRunsResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dropErrorValue = dropErrorValue;
        _dropNotFoundValue = dropNotFoundValue;
        _errorValue = errorValue;
        _v1EngineRunsResponseValue = v1EngineRunsResponseValue;
    }

    private static StartDropError AsDropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default, default, default);

    private static StartDropError AsDropNotFound(DropNotFound value) =>
        new(default, Optional<DropNotFound>.Some(value), default, default, default);

    private static StartDropError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default, default);

    private static StartDropError AsV1EngineRunsResponse(V1EngineRunsResponse value) =>
        new(default, default, default, Optional<V1EngineRunsResponse>.Some(value), default);

    private static StartDropError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value) =>
        _dropNotFoundValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetV1EngineRunsResponse([NotNullWhen(true)] out V1EngineRunsResponse? value) =>
        _v1EngineRunsResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<DropNotFound, TResult> onDropNotFound,
        Func<Error, TResult> onError,
        Func<V1EngineRunsResponse, TResult> onV1EngineRunsResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetDropNotFound(out var dropNotFoundValue) => onDropNotFound(dropNotFoundValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetV1EngineRunsResponse(out var v1EngineRunsResponseValue) => onV1EngineRunsResponse(
                v1EngineRunsResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartDropError)} holds no value.")
        };

    public void Match(Action<DropError> onDropError,
        Action<DropNotFound> onDropNotFound,
        Action<Error> onError,
        Action<V1EngineRunsResponse> onV1EngineRunsResponse,
        Action<RawError> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetDropNotFound(out var dropNotFoundValue)) onDropNotFound(dropNotFoundValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetV1EngineRunsResponse(out var v1EngineRunsResponseValue)) onV1EngineRunsResponse(
            v1EngineRunsResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartDropError)} holds no value.");
    }

    private static Task<StartDropError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 402 or 403 or 500 => response.Json<DropError>().As(AsDropError),
            401 => response.Json<Error>().As(AsError),
            404 => response.Json<DropNotFound>().As(AsDropNotFound),
            429 => response.Json<V1EngineRunsResponse>().As(AsV1EngineRunsResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartDropError> Response { get; } = new(Create);
}
