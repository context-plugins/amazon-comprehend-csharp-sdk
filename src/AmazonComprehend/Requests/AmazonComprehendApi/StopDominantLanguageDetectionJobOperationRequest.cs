using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the StopDominantLanguageDetectionJob operation.
/// </summary>
public sealed record StopDominantLanguageDetectionJobOperationRequest
{
    public required XAmzTargetStopDominantLanguageDetectionJob XAmzTarget { get; init; }
}
