using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the DescribeDocumentClassificationJob operation.
/// </summary>
public sealed record DescribeDocumentClassificationJobOperationRequest
{
    public required XAmzTargetDescribeDocumentClassificationJob XAmzTarget { get; init; }
}
