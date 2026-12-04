using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;
using AicontentdropCom.Models.AnyOf;

namespace AicontentdropCom.Errors;

public sealed class AskDropError : ApiError
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<DropNotFound> _dropNotFoundValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<V1EngineChatResponse> _v1EngineChatResponseValue;

    private AskDropError(Optional<DropError> dropErrorValue,
        Optional<DropNotFound> dropNotFoundValue,
        Optional<Error> errorValue,
        Optional<V1EngineChatResponse> v1EngineChatResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dropErrorValue = dropErrorValue;
        _dropNotFoundValue = dropNotFoundValue;
        _errorValue = errorValue;
        _v1EngineChatResponseValue = v1EngineChatResponseValue;
    }

    private static AskDropError AsDropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default, default, default);

    private static AskDropError AsDropNotFound(DropNotFound value) =>
        new(default, Optional<DropNotFound>.Some(value), default, default, default);

    private static AskDropError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default, default);

    private static AskDropError AsV1EngineChatResponse(V1EngineChatResponse value) =>
        new(default, default, default, Optional<V1EngineChatResponse>.Some(value), default);

    private static AskDropError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value) =>
        _dropNotFoundValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetV1EngineChatResponse([NotNullWhen(true)] out V1EngineChatResponse? value) =>
        _v1EngineChatResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<DropNotFound, TResult> onDropNotFound,
        Func<Error, TResult> onError,
        Func<V1EngineChatResponse, TResult> onV1EngineChatResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetDropNotFound(out var dropNotFoundValue) => onDropNotFound(dropNotFoundValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetV1EngineChatResponse(out var v1EngineChatResponseValue) => onV1EngineChatResponse(
                v1EngineChatResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AskDropError)} holds no value.")
        };

    public void Match(Action<DropError> onDropError,
        Action<DropNotFound> onDropNotFound,
        Action<Error> onError,
        Action<V1EngineChatResponse> onV1EngineChatResponse,
        Action<RawError> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetDropNotFound(out var dropNotFoundValue)) onDropNotFound(dropNotFoundValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetV1EngineChatResponse(out var v1EngineChatResponseValue)) onV1EngineChatResponse(
            v1EngineChatResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AskDropError)} holds no value.");
    }

    private static Task<AskDropError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 402 or 403 or 409 or 500 or 503 => response.Json<DropError>().As(AsDropError),
            401 => response.Json<Error>().As(AsError),
            404 => response.Json<DropNotFound>().As(AsDropNotFound),
            429 => response.Json<V1EngineChatResponse>().As(AsV1EngineChatResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AskDropError> Response { get; } = new(Create);
}
