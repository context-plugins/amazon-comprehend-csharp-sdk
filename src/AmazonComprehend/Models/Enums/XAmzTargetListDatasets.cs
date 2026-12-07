using System;
using System.Text.Json.Serialization;
using AmazonComprehend.Core.Enum;

namespace AmazonComprehend.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDatasets>))]
public sealed class XAmzTargetListDatasets : OpenStringEnum<XAmzTargetListDatasets>
{
    private XAmzTargetListDatasets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDatasets Comprehend20171127ListDatasets = new(
        "Comprehend_20171127.ListDatasets");

    public TResult Match<TResult>(Func<TResult> onComprehend20171127ListDatasets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comprehend20171127ListDatasets => onComprehend20171127ListDatasets(),
            _ => otherwise(Value)
        };

    public void Match(Action onComprehend20171127ListDatasets, Action<string> otherwise)
    {
        if (this == Comprehend20171127ListDatasets) onComprehend20171127ListDatasets();
        else otherwise(Value);
    }
}
