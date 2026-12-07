using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;
using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Models;

public record EntityAmazonComprehendOperationsApi
{
    /// <summary>
    /// The level of confidence that Amazon Comprehend has in the accuracy of the detection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public double? Score { get; init; }

    /// <summary>
    /// The entity type. For entity detection using the built-in model, this field contains one of the standard entity types listed below. For custom entity detection, this field contains one of the entity types that you specified when you trained your custom model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeEntity? Type { get; init; }

    /// <summary>
    /// The text of the entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Text")]
    public string? Text { get; init; }

    /// <summary>
    /// The zero-based offset from the beginning of the source text to the first character in the entity. This field is empty for non-text input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BeginOffset")]
    public int? BeginOffset { get; init; }

    /// <summary>
    /// The zero-based offset from the beginning of the source text to the last character in the entity. This field is empty for non-text input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndOffset")]
    public int? EndOffset { get; init; }

    /// <summary>
    /// A reference to each block for this entity. This field is empty for plain-text input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockReferences")]
    public IReadOnlyList<BlockReference>? BlockReferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EntityAmazonComprehendOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Score.ValueEquals(other.Score)
            && Type.ValueEquals(other.Type)
            && Text.ValueEquals(other.Text)
            && BeginOffset.ValueEquals(other.BeginOffset)
            && EndOffset.ValueEquals(other.EndOffset)
            && BlockReferences.ValueEquals(other.BlockReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Score);
        hash.AddValue(Type);
        hash.AddValue(Text);
        hash.AddValue(BeginOffset);
        hash.AddValue(EndOffset);
        hash.AddValue(BlockReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
