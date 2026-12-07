using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDataset>))]
public sealed class XAmzTargetDescribeDataset : OpenStringEnum<XAmzTargetDescribeDataset>
{
    private XAmzTargetDescribeDataset(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDataset Comprehend20171127DescribeDataset = new(
        "Comprehend_20171127.DescribeDataset");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DescribeDataset, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127DescribeDataset => onComprehend20171127DescribeDataset(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DescribeDataset, Action<string> otherwise)
    {
        if (this == Comprehend20171127DescribeDataset) onComprehend20171127DescribeDataset();
        else otherwise(Value);
    }
}
