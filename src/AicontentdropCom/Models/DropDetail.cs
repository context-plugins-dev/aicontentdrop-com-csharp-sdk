using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// One drop read in full: the drop itself, its transcript with the narration on each line, and its steps.
/// </summary>
public record DropDetail
{
    /// <summary>
    /// One drop, as every caller sees it. <c>phase</c> is a property of the drop, never a place to navigate to; <c>revision</c> is bumped by every write and is what a conditional write is checked against.
    /// </summary>
    [JsonPropertyName("run")]
    public required DropRun Run
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("messages")]
    public required IReadOnlyList<DropMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tasks")]
    public required IReadOnlyList<DropTask> Tasks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Run.ValueEquals(other.Run)
            && Messages.ValueEquals(other.Messages)
            && Tasks.ValueEquals(other.Tasks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Run);
        hash.AddValue(Messages);
        hash.AddValue(Tasks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
