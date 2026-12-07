using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEndpoints>))]
public sealed class XAmzTargetListEndpoints : OpenStringEnum<XAmzTargetListEndpoints>
{
    private XAmzTargetListEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEndpoints Comprehend20171127ListEndpoints = new(
        "Comprehend_20171127.ListEndpoints");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListEndpoints, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127ListEndpoints => onComprehend20171127ListEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListEndpoints, Action<string> otherwise)
    {
        if (this == Comprehend20171127ListEndpoints) onComprehend20171127ListEndpoints();
        else otherwise(Value);
    }
}
