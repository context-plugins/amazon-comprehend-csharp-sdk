using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the ListDominantLanguageDetectionJobs operation.
/// </summary>
public sealed record ListDominantLanguageDetectionJobsOperationRequest
{
    public required XAmzTargetListDominantLanguageDetectionJobs XAmzTarget { get; init; }
}
