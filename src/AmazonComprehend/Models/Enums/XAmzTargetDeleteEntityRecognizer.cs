using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEntityRecognizer>))]
public sealed class XAmzTargetDeleteEntityRecognizer : OpenStringEnum<XAmzTargetDeleteEntityRecognizer>
{
    private XAmzTargetDeleteEntityRecognizer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEntityRecognizer Comprehend20171127DeleteEntityRecognizer = new(
        "Comprehend_20171127.DeleteEntityRecognizer");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127DeleteEntityRecognizer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127DeleteEntityRecognizer => onComprehend20171127DeleteEntityRecognizer(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127DeleteEntityRecognizer, Action<string> otherwise)
    {
        if (this == Comprehend20171127DeleteEntityRecognizer) onComprehend20171127DeleteEntityRecognizer();
        else otherwise(Value);
    }
}
