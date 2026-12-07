using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopTargetedSentimentDetectionJob>))]
public sealed class XAmzTargetStopTargetedSentimentDetectionJob : OpenStringEnum<XAmzTargetStopTargetedSentimentDetectionJob>
{
    private XAmzTargetStopTargetedSentimentDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopTargetedSentimentDetectionJob Comprehend20171127StopTargetedSentimentDetectionJob = new(
        "Comprehend_20171127.StopTargetedSentimentDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127StopTargetedSentimentDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127StopTargetedSentimentDetectionJob => onComprehend20171127StopTargetedSentimentDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127StopTargetedSentimentDetectionJob, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127StopTargetedSentimentDetectionJob) onComprehend20171127StopTargetedSentimentDetectionJob();
        else otherwise(Value);
    }
}
