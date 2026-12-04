using System.Net.Http;

namespace AicontentdropCom.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
