using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record ToxicLabels
{
    /// <summary>
    /// Array of toxic content types identified in the string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Labels")]
    public IReadOnlyList<ToxicContent>? Labels { get; init; }

    /// <summary>
    /// Overall toxicity score for the string. Value range is zero to one, where one is the highest confidence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Toxicity")]
    public double? Toxicity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ToxicLabels? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Labels.ValueEquals(other.Labels)
            && Toxicity.ValueEquals(other.Toxicity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Labels);
        hash.AddValue(Toxicity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
