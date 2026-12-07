using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopPiiEntitiesDetectionJob>))]
public sealed class XAmzTargetStopPiiEntitiesDetectionJob : OpenStringEnum<XAmzTargetStopPiiEntitiesDetectionJob>
{
    private XAmzTargetStopPiiEntitiesDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopPiiEntitiesDetectionJob Comprehend20171127StopPiiEntitiesDetectionJob = new(
        "Comprehend_20171127.StopPiiEntitiesDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127StopPiiEntitiesDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127StopPiiEntitiesDetectionJob => onComprehend20171127StopPiiEntitiesDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127StopPiiEntitiesDetectionJob, Action<string> otherwise)
    {
        if (this == Comprehend20171127StopPiiEntitiesDetectionJob) onComprehend20171127StopPiiEntitiesDetectionJob();
        else otherwise(Value);
    }
}
