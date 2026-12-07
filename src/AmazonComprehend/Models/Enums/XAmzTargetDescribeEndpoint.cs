using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpoint>))]
public sealed class XAmzTargetDescribeEndpoint : OpenStringEnum<XAmzTargetDescribeEndpoint>
{
    private XAmzTargetDescribeEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpoint Comprehend20171127DescribeEndpoint = new(
        "Comprehend_20171127.DescribeEndpoint");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DescribeEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127DescribeEndpoint => onComprehend20171127DescribeEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DescribeEndpoint, Action<string> otherwise)
    {
        if (this == Comprehend20171127DescribeEndpoint) onComprehend20171127DescribeEndpoint();
        else otherwise(Value);
    }
}
