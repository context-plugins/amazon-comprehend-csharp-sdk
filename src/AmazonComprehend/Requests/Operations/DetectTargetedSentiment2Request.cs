using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.Operations;

/// <summary>
/// The inputs of the DetectTargetedSentiment2 operation.
/// </summary>
public sealed record DetectTargetedSentiment2Request
{
    public required XAmzTargetDetectTargetedSentiment XAmzTarget { get; init; }
}
