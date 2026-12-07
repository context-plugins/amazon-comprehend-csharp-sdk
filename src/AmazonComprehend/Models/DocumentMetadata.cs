using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record DocumentMetadata
{
    /// <summary>
    /// Number of pages in the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pages")]
    public int? Pages { get; init; }

    /// <summary>
    /// List of pages in the document, with the number of characters extracted from each page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtractedCharacters")]
    public IReadOnlyList<ExtractedCharactersListItem>? ExtractedCharacters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DocumentMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Pages.ValueEquals(other.Pages)
            && ExtractedCharacters.ValueEquals(other.ExtractedCharacters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Pages);
        hash.AddValue(ExtractedCharacters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
