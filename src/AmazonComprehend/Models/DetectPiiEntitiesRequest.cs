using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Models;
using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Models;

public record DetectPiiEntitiesRequest
{
    /// <summary>
    /// A UTF-8 text string. The maximum string size is 100 KB.
    /// </summary>
    [JsonPropertyName("Text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The language of the input text. Enter the language code for English (en) or Spanish (es).
    /// </summary>
    [JsonPropertyName("LanguageCode")]
    public required LanguageCodeDetectPiiEntitiesRequest LanguageCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
