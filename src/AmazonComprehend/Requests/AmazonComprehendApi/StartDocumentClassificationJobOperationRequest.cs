using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the StartDocumentClassificationJob operation.
/// </summary>
public sealed record StartDocumentClassificationJobOperationRequest
{
    public required XAmzTargetStartDocumentClassificationJob XAmzTarget { get; init; }
}
