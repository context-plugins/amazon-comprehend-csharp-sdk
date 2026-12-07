using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDetectPiiEntities>))]
public sealed class XAmzTargetDetectPiiEntities : OpenStringEnum<XAmzTargetDetectPiiEntities>
{
    private XAmzTargetDetectPiiEntities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDetectPiiEntities Comprehend20171127DetectPiiEntities = new(
        "Comprehend_20171127.DetectPiiEntities");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DetectPiiEntities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127DetectPiiEntities => onComprehend20171127DetectPiiEntities(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DetectPiiEntities, Action<string> otherwise)
    {
        if (this == Comprehend20171127DetectPiiEntities) onComprehend20171127DetectPiiEntities();
        else otherwise(Value);
    }
}
