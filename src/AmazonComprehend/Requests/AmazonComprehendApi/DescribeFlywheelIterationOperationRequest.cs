using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the DescribeFlywheelIteration operation.
/// </summary>
public sealed record DescribeFlywheelIterationOperationRequest
{
    public required XAmzTargetDescribeFlywheelIteration XAmzTarget { get; init; }
}
