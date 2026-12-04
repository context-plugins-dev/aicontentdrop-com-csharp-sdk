using System.ComponentModel.DataAnnotations;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the AnalyzeReference operation.
/// </summary>
public sealed record AnalyzeReferenceRequest
{
    /// <summary>
    /// How long to hold the request for the reading of an image or a clip of up to 30 seconds, in milliseconds. Clamped to 5000-55000; without it the request waits up to 55000. When the wait ends first the answer is 202 <c>analyzing</c> and the reading finishes on its own. A clip longer than 30 seconds is answered 202 at once, whatever this says.
    /// </summary>
    [Minimum(5000)]
    [Maximum(55000)]
    public int XAcdReferenceWaitMs { get; init; } = 55000;

    /// <summary>
    /// The image (JPEG, PNG or WebP, up to 20 MB) or clip (MP4, MOV or WebM, up to 200 MB). One file.
    /// </summary>
    public required BinaryContent File { get; init; }

    /// <summary>
    /// The rights declaration as JSON text, <c>{"basis": "own_work", "confirmed": true}</c>, where <c>basis</c> is <c>own_work</c>, <c>licensed</c> or <c>permission</c>. Required for a video.
    /// </summary>
    public string? Rights { get; init; }

    /// <summary>
    /// Optional: the caller's own words about the reference.
    /// </summary>
    [MaxLength(1500)]
    public string? Context { get; init; }
}
