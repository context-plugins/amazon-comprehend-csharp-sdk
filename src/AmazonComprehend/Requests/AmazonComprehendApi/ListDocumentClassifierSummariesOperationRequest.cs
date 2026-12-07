using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the ListDocumentClassifierSummaries operation.
/// </summary>
public sealed record ListDocumentClassifierSummariesOperationRequest
{
    public required XAmzTargetListDocumentClassifierSummaries XAmzTarget { get; init; }
}
