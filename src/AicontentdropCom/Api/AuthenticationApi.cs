using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AicontentdropCom.Core;
using AicontentdropCom.Core.Authentication;
using AicontentdropCom.Core.Exceptions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Request;
using AicontentdropCom.Core.Response;
using AicontentdropCom.Errors;
using AicontentdropCom.Models;
using AicontentdropCom.Requests.AuthenticationApi;

namespace AicontentdropCom.Api;

public sealed class AuthenticationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AuthenticationApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Start account creation for a human
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SignupInitiated"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InitiateSignupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends the given address a sign-in link and returns 202. The account is not usable until the human clicks it — that click is what confirms the mailbox and releases the 10 free credits, and it is the one step an agent cannot perform. There is deliberately NO password parameter: an agent should never hold a user's password. An address that already has an account gets the same response, so this cannot be used to test who is registered. Rate limited to 5 per hour per IP.
    /// </remarks>
    public Task<SignupInitiated> InitiateSignup(InitiateSignupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/auth/register"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SignupInitiated>(),
            InitiateSignupError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
