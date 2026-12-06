using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AidellyAi.Core.ErrorResponse;
using AidellyAi.Core.Models;
using AidellyAi.Models;

namespace AidellyAi.Errors;

public sealed class CreateClientReviewLinkError : ApiError
{
    private readonly Optional<ErrorEnvelope> _errorEnvelopeValue;

    private CreateClientReviewLinkError(Optional<ErrorEnvelope> errorEnvelopeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorEnvelopeValue = errorEnvelopeValue;
    }

    private static CreateClientReviewLinkError AsErrorEnvelope(ErrorEnvelope value) =>
        new(Optional<ErrorEnvelope>.Some(value), default);

    private static CreateClientReviewLinkError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetErrorEnvelope([NotNullWhen(true)] out ErrorEnvelope? value) =>
        _errorEnvelopeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorEnvelope, TResult> onErrorEnvelope, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorEnvelope(out var errorEnvelopeValue) => onErrorEnvelope(errorEnvelopeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateClientReviewLinkError)} holds no value.")
        };

    public void Match(Action<ErrorEnvelope> onErrorEnvelope, Action<RawError> otherwise)
    {
        if (TryGetErrorEnvelope(out var errorEnvelopeValue)) onErrorEnvelope(errorEnvelopeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateClientReviewLinkError)} holds no value.");
    }

    private static Task<CreateClientReviewLinkError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 403 or 409 or 429 or 500 => response.Json<ErrorEnvelope>().As(AsErrorEnvelope),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateClientReviewLinkError> Response { get; } = new(Create);
}
