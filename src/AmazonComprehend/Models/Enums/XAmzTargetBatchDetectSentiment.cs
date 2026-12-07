using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchDetectSentiment>))]
public sealed class XAmzTargetBatchDetectSentiment : OpenStringEnum<XAmzTargetBatchDetectSentiment>
{
    private XAmzTargetBatchDetectSentiment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchDetectSentiment Comprehend20171127BatchDetectSentiment = new(
        "Comprehend_20171127.BatchDetectSentiment");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127BatchDetectSentiment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127BatchDetectSentiment => onComprehend20171127BatchDetectSentiment(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127BatchDetectSentiment, Action<string> otherwise)
    {
        if (this == Comprehend20171127BatchDetectSentiment) onComprehend20171127BatchDetectSentiment();
        else otherwise(Value);
    }
}
