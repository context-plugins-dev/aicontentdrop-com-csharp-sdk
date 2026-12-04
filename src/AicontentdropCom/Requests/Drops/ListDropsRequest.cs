using System;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Requests.Drops;

/// <summary>
/// The inputs of the ListDrops operation.
/// </summary>
public sealed record ListDropsRequest
{
    /// <summary>
    /// How many to return, 1-100. Defaults to the server's page size.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int? Limit { get; init; }

    /// <summary>
    /// Return drops updated before this timestamp, for paging.
    /// </summary>
    public DateTimeOffset? Before { get; init; }
}
