using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record EntityRecognizerMetadata
{
    /// <summary>
    /// The number of documents in the input data that were used to train the entity recognizer. Typically this is 80 to 90 percent of the input documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfTrainedDocuments")]
    public int? NumberOfTrainedDocuments { get; init; }

    /// <summary>
    /// The number of documents in the input data that were used to test the entity recognizer. Typically this is 10 to 20 percent of the input documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfTestDocuments")]
    public int? NumberOfTestDocuments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationMetrics")]
    public EntityRecognizerEvaluationMetrics? EvaluationMetrics { get; init; }

    /// <summary>
    /// Entity types from the metadata of an entity recognizer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityTypes")]
    public IReadOnlyList<EntityRecognizerMetadataEntityTypesListItem>? EntityTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EntityRecognizerMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumberOfTrainedDocuments.ValueEquals(other.NumberOfTrainedDocuments)
            && NumberOfTestDocuments.ValueEquals(other.NumberOfTestDocuments)
            && EvaluationMetrics.ValueEquals(other.EvaluationMetrics)
            && EntityTypes.ValueEquals(other.EntityTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumberOfTrainedDocuments);
        hash.AddValue(NumberOfTestDocuments);
        hash.AddValue(EvaluationMetrics);
        hash.AddValue(EntityTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
