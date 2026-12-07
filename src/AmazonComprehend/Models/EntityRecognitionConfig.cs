using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record EntityRecognitionConfig
{
    /// <summary>
    /// Up to 25 entity types that the model is trained to recognize.
    /// </summary>
    [JsonPropertyName("EntityTypes")]
    public required IReadOnlyList<EntityTypesListItem> EntityTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EntityRecognitionConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntityTypes.ValueEquals(other.EntityTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntityTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
