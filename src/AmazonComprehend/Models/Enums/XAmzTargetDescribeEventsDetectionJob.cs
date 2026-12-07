using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventsDetectionJob>))]
public sealed class XAmzTargetDescribeEventsDetectionJob : OpenStringEnum<XAmzTargetDescribeEventsDetectionJob>
{
    private XAmzTargetDescribeEventsDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventsDetectionJob Comprehend20171127DescribeEventsDetectionJob = new(
        "Comprehend_20171127.DescribeEventsDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DescribeEventsDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127DescribeEventsDetectionJob => onComprehend20171127DescribeEventsDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DescribeEventsDetectionJob, Action<string> otherwise)
    {
        if (this == Comprehend20171127DescribeEventsDetectionJob) onComprehend20171127DescribeEventsDetectionJob();
        else otherwise(Value);
    }
}
