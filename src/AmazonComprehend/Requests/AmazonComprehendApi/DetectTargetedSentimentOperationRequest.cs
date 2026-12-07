using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the DetectTargetedSentiment operation.
/// </summary>
public sealed record DetectTargetedSentimentOperationRequest
{
    public required XAmzTargetDetectTargetedSentiment XAmzTarget { get; init; }
}
