using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the DescribeDominantLanguageDetectionJob operation.
/// </summary>
public sealed record DescribeDominantLanguageDetectionJobOperationRequest
{
    public required XAmzTargetDescribeDominantLanguageDetectionJob XAmzTarget { get; init; }
}
