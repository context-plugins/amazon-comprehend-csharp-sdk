using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopSentimentDetectionJob>))]
public sealed class XAmzTargetStopSentimentDetectionJob : OpenStringEnum<XAmzTargetStopSentimentDetectionJob>
{
    private XAmzTargetStopSentimentDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopSentimentDetectionJob Comprehend20171127StopSentimentDetectionJob = new(
        "Comprehend_20171127.StopSentimentDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127StopSentimentDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127StopSentimentDetectionJob => onComprehend20171127StopSentimentDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127StopSentimentDetectionJob, Action<string> otherwise)
    {
        if (this == Comprehend20171127StopSentimentDetectionJob) onComprehend20171127StopSentimentDetectionJob();
        else otherwise(Value);
    }
}
