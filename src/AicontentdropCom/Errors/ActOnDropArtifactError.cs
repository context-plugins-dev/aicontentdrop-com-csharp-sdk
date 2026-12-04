using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;
using AicontentdropCom.Models.AnyOf;

namespace AicontentdropCom.Errors;

public sealed class ActOnDropArtifactError : ApiError
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<DropNotFound> _dropNotFoundValue;

    private readonly Optional<Error> _errorValue;

    private ActOnDropArtifactError(Optional<DropError> dropErrorValue,
        Optional<DropNotFound> dropNotFoundValue,
        Optional<Error> errorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _dropErrorValue = dropErrorValue;
        _dropNotFoundValue = dropNotFoundValue;
        _errorValue = errorValue;
    }

    private static ActOnDropArtifactError AsDropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default, default);

    private static ActOnDropArtifactError AsDropNotFound(DropNotFound value) =>
        new(default, Optional<DropNotFound>.Some(value), default, default);

    private static ActOnDropArtifactError AsError(Error value) =>
        new(default, default, Optional<Error>.Some(value), default);

    private static ActOnDropArtifactError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetDropNotFound([NotNullWhen(true)] out DropNotFound? value) =>
        _dropNotFoundValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<DropNotFound, TResult> onDropNotFound,
        Func<Error, TResult> onError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetDropNotFound(out var dropNotFoundValue) => onDropNotFound(dropNotFoundValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ActOnDropArtifactError)} holds no value.")
        };

    public void Match(Action<DropError> onDropError,
        Action<DropNotFound> onDropNotFound,
        Action<Error> onError,
        Action<RawError> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetDropNotFound(out var dropNotFoundValue)) onDropNotFound(dropNotFoundValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ActOnDropArtifactError)} holds no value.");
    }

    private static Task<ActOnDropArtifactError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 409 or 500 => response.Json<DropError>().As(AsDropError),
            401 or 429 => response.Json<Error>().As(AsError),
            404 => response.Json<DropNotFound>().As(AsDropNotFound),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ActOnDropArtifactError> Response { get; } = new(Create);
}
