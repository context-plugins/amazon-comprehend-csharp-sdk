using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateFlywheel>))]
public sealed class XAmzTargetCreateFlywheel : OpenStringEnum<XAmzTargetCreateFlywheel>
{
    private XAmzTargetCreateFlywheel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateFlywheel Comprehend20171127CreateFlywheel = new(
        "Comprehend_20171127.CreateFlywheel");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127CreateFlywheel, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127CreateFlywheel => onComprehend20171127CreateFlywheel(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127CreateFlywheel, Action<string> otherwise)
    {
        if (this == Comprehend20171127CreateFlywheel) onComprehend20171127CreateFlywheel();
        else otherwise(Value);
    }
}
