using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AicontentdropCom.Core.ErrorResponse;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models;

namespace AicontentdropCom.Errors;

public sealed class GenerateImageError : ApiError
{
    private readonly Optional<Error> _errorValue;

    private readonly Optional<GenerationError> _generationErrorValue;

    private GenerateImageError(Optional<Error> errorValue,
        Optional<GenerationError> generationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorValue = errorValue;
        _generationErrorValue = generationErrorValue;
    }

    private static GenerateImageError AsError(Error value) => new(Optional<Error>.Some(value), default, default);

    private static GenerateImageError AsGenerationError(GenerationError value) =>
        new(default, Optional<GenerationError>.Some(value), default);

    private static GenerateImageError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetGenerationError([NotNullWhen(true)] out GenerationError? value) =>
        _generationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error, TResult> onError,
        Func<GenerationError, TResult> onGenerationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetGenerationError(out var generationErrorValue) => onGenerationError(generationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GenerateImageError)} holds no value.")
        };

    public void Match(Action<Error> onError, Action<GenerationError> onGenerationError, Action<RawError> otherwise)
    {
        if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetGenerationError(out var generationErrorValue)) onGenerationError(generationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GenerateImageError)} holds no value.");
    }

    private static Task<GenerateImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 402 or 409 => response.Json<GenerationError>().As(AsGenerationError),
            401 or 429 or 500 => response.Json<Error>().As(AsError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GenerateImageError> Response { get; } = new(Create);
}
