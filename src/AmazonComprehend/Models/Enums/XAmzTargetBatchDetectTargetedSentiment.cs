using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchDetectTargetedSentiment>))]
public sealed class XAmzTargetBatchDetectTargetedSentiment : OpenStringEnum<XAmzTargetBatchDetectTargetedSentiment>
{
    private XAmzTargetBatchDetectTargetedSentiment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchDetectTargetedSentiment Comprehend20171127BatchDetectTargetedSentiment = new(
        "Comprehend_20171127.BatchDetectTargetedSentiment");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127BatchDetectTargetedSentiment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Comprehend20171127BatchDetectTargetedSentiment => onComprehend20171127BatchDetectTargetedSentiment(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127BatchDetectTargetedSentiment, Action<string> otherwise)
    {
        if (this == Comprehend20171127BatchDetectTargetedSentiment) onComprehend20171127BatchDetectTargetedSentiment();
        else otherwise(Value);
    }
}
