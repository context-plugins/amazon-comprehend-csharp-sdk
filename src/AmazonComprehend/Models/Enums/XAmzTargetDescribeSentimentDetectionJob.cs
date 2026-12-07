using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSentimentDetectionJob>))]
public sealed class XAmzTargetDescribeSentimentDetectionJob : OpenStringEnum<XAmzTargetDescribeSentimentDetectionJob>
{
    private XAmzTargetDescribeSentimentDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSentimentDetectionJob Comprehend20171127DescribeSentimentDetectionJob = new(
        "Comprehend_20171127.DescribeSentimentDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DescribeSentimentDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127DescribeSentimentDetectionJob => onComprehend20171127DescribeSentimentDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DescribeSentimentDetectionJob, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127DescribeSentimentDetectionJob) onComprehend20171127DescribeSentimentDetectionJob();
        else otherwise(Value);
    }
}
