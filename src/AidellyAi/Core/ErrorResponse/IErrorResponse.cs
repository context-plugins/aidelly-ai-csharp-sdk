using System.Threading;
using System.Threading.Tasks;
using AidellyAi.Core.Models;

namespace AidellyAi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
