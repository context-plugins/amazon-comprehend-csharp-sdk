using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Models;

namespace AmazonComprehend.Models;

public record DescribeEndpointRequest
{
    /// <summary>
    /// The Amazon Resource Number (ARN) of the endpoint being described.
    /// </summary>
    [JsonPropertyName("EndpointArn")]
    public required string EndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
