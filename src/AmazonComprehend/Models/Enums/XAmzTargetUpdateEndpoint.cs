using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEndpoint>))]
public sealed class XAmzTargetUpdateEndpoint : OpenStringEnum<XAmzTargetUpdateEndpoint>
{
    private XAmzTargetUpdateEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEndpoint Comprehend20171127UpdateEndpoint = new(
        "Comprehend_20171127.UpdateEndpoint");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127UpdateEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127UpdateEndpoint => onComprehend20171127UpdateEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127UpdateEndpoint, Action<string> otherwise)
    {
        if (this == Comprehend20171127UpdateEndpoint) onComprehend20171127UpdateEndpoint();
        else otherwise(Value);
    }
}
