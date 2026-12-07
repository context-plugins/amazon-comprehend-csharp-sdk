using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record BatchDetectDominantLanguageRequest
{
    /// <summary>
    /// A list containing the UTF-8 encoded text of the input documents. The list can contain a maximum of 25 documents. Each document should contain at least 20 characters. The maximum size of each document is 5 KB.
    /// </summary>
    [JsonPropertyName("TextList")]
    public required IReadOnlyList<string> TextList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDetectDominantLanguageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TextList.ValueEquals(other.TextList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TextList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
