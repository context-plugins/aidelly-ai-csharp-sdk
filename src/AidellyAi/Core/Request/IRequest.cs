using System.Net.Http;

namespace AidellyAi.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
