using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record StopTrainingDocumentClassifierRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the document classifier currently being trained.
    /// </summary>
    [JsonPropertyName("DocumentClassifierArn")]
    public required string DocumentClassifierArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
