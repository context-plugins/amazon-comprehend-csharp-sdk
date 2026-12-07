using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the StartFlywheelIteration operation.
/// </summary>
public sealed record StartFlywheelIterationOperationRequest
{
    public required XAmzTargetStartFlywheelIteration XAmzTarget { get; init; }
}
