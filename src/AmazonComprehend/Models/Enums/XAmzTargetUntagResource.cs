using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource Comprehend20171127UntagResource = new(
        "Comprehend_20171127.UntagResource");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127UntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127UntagResource => onComprehend20171127UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127UntagResource, Action<string> otherwise)
    {
        if (this == Comprehend20171127UntagResource) onComprehend20171127UntagResource();
        else otherwise(Value);
    }
}
