using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record BlockReference
{
    /// <summary>
    /// Unique identifier for the block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockId")]
    public string? BlockId { get; init; }

    /// <summary>
    /// Offset of the start of the block within its parent block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BeginOffset")]
    public int? BeginOffset { get; init; }

    /// <summary>
    /// Offset of the end of the block within its parent block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndOffset")]
    public int? EndOffset { get; init; }

    /// <summary>
    /// List of child blocks within this block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChildBlocks")]
    public IReadOnlyList<ChildBlock>? ChildBlocks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BlockReference? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BlockId.ValueEquals(other.BlockId)
            && BeginOffset.ValueEquals(other.BeginOffset)
            && EndOffset.ValueEquals(other.EndOffset)
            && ChildBlocks.ValueEquals(other.ChildBlocks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BlockId);
        hash.AddValue(BeginOffset);
        hash.AddValue(EndOffset);
        hash.AddValue(ChildBlocks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
