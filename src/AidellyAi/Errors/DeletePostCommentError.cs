using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AidellyAi.Core.ErrorResponse;
using AidellyAi.Core.Models;
using AidellyAi.Models;

namespace AidellyAi.Errors;

public sealed class DeletePostCommentError : ApiError
{
    private readonly Optional<ErrorEnvelopeAidellyPublicPostsApi> _errorEnvelopeAidellyPublicPostsApiValue;

    private DeletePostCommentError(Optional<ErrorEnvelopeAidellyPublicPostsApi> errorEnvelopeAidellyPublicPostsApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorEnvelopeAidellyPublicPostsApiValue = errorEnvelopeAidellyPublicPostsApiValue;
    }

    private static DeletePostCommentError AsErrorEnvelopeAidellyPublicPostsApi(ErrorEnvelopeAidellyPublicPostsApi value) =>
        new(Optional<ErrorEnvelopeAidellyPublicPostsApi>.Some(value), default);

    private static DeletePostCommentError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetErrorEnvelopeAidellyPublicPostsApi([NotNullWhen(true)] out ErrorEnvelopeAidellyPublicPostsApi? value) =>
        _errorEnvelopeAidellyPublicPostsApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorEnvelopeAidellyPublicPostsApi, TResult> onErrorEnvelopeAidellyPublicPostsApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorEnvelopeAidellyPublicPostsApi(
                out var errorEnvelopeAidellyPublicPostsApiValue) => onErrorEnvelopeAidellyPublicPostsApi(
                errorEnvelopeAidellyPublicPostsApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeletePostCommentError)} holds no value.")
        };

    public void Match(Action<ErrorEnvelopeAidellyPublicPostsApi> onErrorEnvelopeAidellyPublicPostsApi,
        Action<RawError> otherwise)
    {
        if (TryGetErrorEnvelopeAidellyPublicPostsApi(
            out var errorEnvelopeAidellyPublicPostsApiValue)) onErrorEnvelopeAidellyPublicPostsApi(
            errorEnvelopeAidellyPublicPostsApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeletePostCommentError)} holds no value.");
    }

    private static Task<DeletePostCommentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 404 or 429 or 500 => response.Json<ErrorEnvelopeAidellyPublicPostsApi>().As(
                AsErrorEnvelopeAidellyPublicPostsApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeletePostCommentError> Response { get; } = new(Create);
}
