using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the DetectEntities operation.
/// </summary>
public sealed record DetectEntitiesOperationRequest
{
    public required XAmzTargetDetectEntities XAmzTarget { get; init; }
}
