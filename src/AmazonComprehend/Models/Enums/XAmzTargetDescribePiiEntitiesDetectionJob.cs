using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePiiEntitiesDetectionJob>))]
public sealed class XAmzTargetDescribePiiEntitiesDetectionJob : OpenStringEnum<XAmzTargetDescribePiiEntitiesDetectionJob>
{
    private XAmzTargetDescribePiiEntitiesDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePiiEntitiesDetectionJob Comprehend20171127DescribePiiEntitiesDetectionJob = new(
        "Comprehend_20171127.DescribePiiEntitiesDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DescribePiiEntitiesDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127DescribePiiEntitiesDetectionJob => onComprehend20171127DescribePiiEntitiesDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DescribePiiEntitiesDetectionJob, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127DescribePiiEntitiesDetectionJob) onComprehend20171127DescribePiiEntitiesDetectionJob();
        else otherwise(Value);
    }
}
