using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Extensions;
using AmazonComprehend.Core.Models;
using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Models;

public record DetectToxicContentRequest
{
    /// <summary>
    /// A list of up to 10 text strings. Each string has a maximum size of 1 KB, and the maximum size of the list is 10 KB.
    /// </summary>
    [JsonPropertyName("TextSegments")]
    public required IReadOnlyList<TextSegment> TextSegments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The language of the input text. Currently, English is the only supported language.
    /// </summary>
    [JsonPropertyName("LanguageCode")]
    public required LanguageCodeDetectToxicContentRequest LanguageCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectToxicContentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TextSegments.ValueEquals(other.TextSegments)
            && LanguageCode.ValueEquals(other.LanguageCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TextSegments);
        hash.AddValue(LanguageCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
