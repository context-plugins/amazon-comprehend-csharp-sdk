using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResourcePolicy>))]
public sealed class XAmzTargetDeleteResourcePolicy : OpenStringEnum<XAmzTargetDeleteResourcePolicy>
{
    private XAmzTargetDeleteResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResourcePolicy Comprehend20171127DeleteResourcePolicy = new(
        "Comprehend_20171127.DeleteResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DeleteResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127DeleteResourcePolicy => onComprehend20171127DeleteResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DeleteResourcePolicy, Action<string> otherwise)
    {
        if (this == Comprehend20171127DeleteResourcePolicy) onComprehend20171127DeleteResourcePolicy();
        else otherwise(Value);
    }
}
