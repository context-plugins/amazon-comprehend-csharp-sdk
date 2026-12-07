using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDetectSyntax>))]
public sealed class XAmzTargetDetectSyntax : OpenStringEnum<XAmzTargetDetectSyntax>
{
    private XAmzTargetDetectSyntax(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDetectSyntax Comprehend20171127DetectSyntax = new(
        "Comprehend_20171127.DetectSyntax");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DetectSyntax, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127DetectSyntax => onComprehend20171127DetectSyntax(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DetectSyntax, Action<string> otherwise)
    {
        if (this == Comprehend20171127DetectSyntax) onComprehend20171127DetectSyntax();
        else otherwise(Value);
    }
}
