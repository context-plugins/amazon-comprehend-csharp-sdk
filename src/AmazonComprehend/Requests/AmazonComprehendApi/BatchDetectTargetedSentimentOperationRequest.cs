using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the BatchDetectTargetedSentiment operation.
/// </summary>
public sealed record BatchDetectTargetedSentimentOperationRequest
{
    public required XAmzTargetBatchDetectTargetedSentiment XAmzTarget { get; init; }
}
