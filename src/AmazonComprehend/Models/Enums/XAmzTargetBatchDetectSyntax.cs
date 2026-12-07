using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchDetectSyntax>))]
public sealed class XAmzTargetBatchDetectSyntax : OpenStringEnum<XAmzTargetBatchDetectSyntax>
{
    private XAmzTargetBatchDetectSyntax(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchDetectSyntax Comprehend20171127BatchDetectSyntax = new(
        "Comprehend_20171127.BatchDetectSyntax");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127BatchDetectSyntax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127BatchDetectSyntax => onComprehend20171127BatchDetectSyntax(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127BatchDetectSyntax, Action<string> otherwise)
    {
        if (this == Comprehend20171127BatchDetectSyntax) onComprehend20171127BatchDetectSyntax();
        else otherwise(Value);
    }
}
