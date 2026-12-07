using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the StopKeyPhrasesDetectionJob operation.
/// </summary>
public sealed record StopKeyPhrasesDetectionJobOperationRequest
{
    public required XAmzTargetStopKeyPhrasesDetectionJob XAmzTarget { get; init; }
}
