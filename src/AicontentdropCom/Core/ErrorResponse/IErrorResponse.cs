using System.Threading;
using System.Threading.Tasks;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
