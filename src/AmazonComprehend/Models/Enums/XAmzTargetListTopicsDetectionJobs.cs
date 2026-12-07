using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTopicsDetectionJobs>))]
public sealed class XAmzTargetListTopicsDetectionJobs : OpenStringEnum<XAmzTargetListTopicsDetectionJobs>
{
    private XAmzTargetListTopicsDetectionJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTopicsDetectionJobs Comprehend20171127ListTopicsDetectionJobs = new(
        "Comprehend_20171127.ListTopicsDetectionJobs");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListTopicsDetectionJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127ListTopicsDetectionJobs => onComprehend20171127ListTopicsDetectionJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListTopicsDetectionJobs, Action<string> otherwise)
    {
        if (this == Comprehend20171127ListTopicsDetectionJobs) onComprehend20171127ListTopicsDetectionJobs();
        else otherwise(Value);
    }
}
