using System.ComponentModel.DataAnnotations;
using AicontentdropCom.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Requests.Generation;

/// <summary>
/// The inputs of the GenerateImage operation.
/// </summary>
public sealed record GenerateImageRequest
{
    /// <summary>
    /// Query-parameter form of the X-Sandbox header, for clients that cannot set headers.
    /// </summary>
    public Sandbox? Sandbox { get; init; }

    /// <summary>
    /// Send <c>true</c> to rehearse this call. Returns a synthetic completed generation: no provider call, no credits, no history row. Validation still runs. Works without an API key, so the response shape is observable before a credential exists. Documented at https://aicontentdrop.com/docs/sandbox.
    /// </summary>
    public XSandbox? XSandbox { get; init; }

    /// <summary>
    /// Client-generated key (max 200 characters). A retry with the same key returns the FIRST response instead of starting a second generation. The same key with a different body is a 409. Keys are retained 24 hours.
    /// </summary>
    [MaxLength(200)]
    public string? IdempotencyKey { get; init; }

    public required V1GenerateImageRequest Body { get; init; }
}
