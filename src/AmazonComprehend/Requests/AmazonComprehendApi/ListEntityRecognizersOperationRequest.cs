using AmazonComprehend.Models.Enums;

namespace AmazonComprehend.Requests.AmazonComprehendApi;

/// <summary>
/// The inputs of the ListEntityRecognizers operation.
/// </summary>
public sealed record ListEntityRecognizersOperationRequest
{
    public required XAmzTargetListEntityRecognizers XAmzTarget { get; init; }
}
