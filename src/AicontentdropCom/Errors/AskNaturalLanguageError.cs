using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;

namespace AicontentdropCom.Errors;

public sealed class AskNaturalLanguageError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private AskNaturalLanguageError(Optional<Error> errorValue, Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
    }

    private static AskNaturalLanguageError AsError(Error value) => new(Optional<Error>.Some(value), default);

    private static AskNaturalLanguageError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AskNaturalLanguageError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AskNaturalLanguageError)} holds no value.");
    }

    private static Task<AskNaturalLanguageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 429 or 500 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AskNaturalLanguageError> Response { get; } = new(Create);
}
