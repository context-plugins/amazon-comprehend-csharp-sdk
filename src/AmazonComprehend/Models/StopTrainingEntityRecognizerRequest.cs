using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record StopTrainingEntityRecognizerRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the entity recognizer currently being trained.
    /// </summary>
    [JsonPropertyName("EntityRecognizerArn")]
    public required string EntityRecognizerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
