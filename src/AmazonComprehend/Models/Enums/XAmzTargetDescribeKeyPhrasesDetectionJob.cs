using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeKeyPhrasesDetectionJob>))]
public sealed class XAmzTargetDescribeKeyPhrasesDetectionJob : OpenStringEnum<XAmzTargetDescribeKeyPhrasesDetectionJob>
{
    private XAmzTargetDescribeKeyPhrasesDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeKeyPhrasesDetectionJob Comprehend20171127DescribeKeyPhrasesDetectionJob = new(
        "Comprehend_20171127.DescribeKeyPhrasesDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DescribeKeyPhrasesDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127DescribeKeyPhrasesDetectionJob => onComprehend20171127DescribeKeyPhrasesDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DescribeKeyPhrasesDetectionJob, Action<string> otherwise)
    {
        if (this ==
            Comprehend20171127DescribeKeyPhrasesDetectionJob) onComprehend20171127DescribeKeyPhrasesDetectionJob();
        else otherwise(Value);
    }
}
