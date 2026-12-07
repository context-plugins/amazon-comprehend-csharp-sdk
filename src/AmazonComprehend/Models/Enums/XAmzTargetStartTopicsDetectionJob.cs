using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartTopicsDetectionJob>))]
public sealed class XAmzTargetStartTopicsDetectionJob : OpenStringEnum<XAmzTargetStartTopicsDetectionJob>
{
    private XAmzTargetStartTopicsDetectionJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartTopicsDetectionJob Comprehend20171127StartTopicsDetectionJob = new(
        "Comprehend_20171127.StartTopicsDetectionJob");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127StartTopicsDetectionJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127StartTopicsDetectionJob => onComprehend20171127StartTopicsDetectionJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127StartTopicsDetectionJob, Action<string> otherwise)
    {
        if (this == Comprehend20171127StartTopicsDetectionJob) onComprehend20171127StartTopicsDetectionJob();
        else otherwise(Value);
    }
}
