using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the DescribeDocumentClassifier operation.
/// </summary>
public sealed record DescribeDocumentClassifierOperationRequest
{
    public required XAmzTargetDescribeDocumentClassifier XAmzTarget { get; init; }
}
