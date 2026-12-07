using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEntitiesDetectionJobs>))]
public sealed class XAmzTargetListEntitiesDetectionJobs : OpenStringEnum<XAmzTargetListEntitiesDetectionJobs>
{
    private XAmzTargetListEntitiesDetectionJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEntitiesDetectionJobs Comprehend20171127ListEntitiesDetectionJobs = new(
        "Comprehend_20171127.ListEntitiesDetectionJobs");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListEntitiesDetectionJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127ListEntitiesDetectionJobs => onComprehend20171127ListEntitiesDetectionJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListEntitiesDetectionJobs, Action<string> otherwise)
    {
        if (this == Comprehend20171127ListEntitiesDetectionJobs) onComprehend20171127ListEntitiesDetectionJobs();
        else otherwise(Value);
    }
}
