using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;
using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Models;

public record DocumentClassificationConfig
{
    /// <summary>
    /// Classification mode indicates whether the documents are MULTI_CLASS or MULTI_LABEL.
    /// </summary>
    [JsonPropertyName("Mode")]
    public required ModeDocumentClassificationConfig Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One or more labels to associate with the custom classifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Labels")]
    public IReadOnlyList<string>? Labels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DocumentClassificationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mode.ValueEquals(other.Mode)
            && Labels.ValueEquals(other.Labels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mode);
        hash.AddValue(Labels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
