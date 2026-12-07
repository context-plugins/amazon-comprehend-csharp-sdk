using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTargetedSentimentDetectionJobs>))]
public sealed class XAmzTargetListTargetedSentimentDetectionJobs : OpenStringEnum<XAmzTargetListTargetedSentimentDetectionJobs>
{
    private XAmzTargetListTargetedSentimentDetectionJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTargetedSentimentDetectionJobs Comprehend20171127ListTargetedSentimentDetectionJobs = new(
        "Comprehend_20171127.ListTargetedSentimentDetectionJobs");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListTargetedSentimentDetectionJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127ListTargetedSentimentDetectionJobs => onComprehend20171127ListTargetedSentimentDetectionJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListTargetedSentimentDetectionJobs, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127ListTargetedSentimentDetectionJobs) onComprehend20171127ListTargetedSentimentDetectionJobs();
        else otherwise(Value);
    }
}
